using Domain.Behaviors;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;

namespace Application.Orders.Commands.CancelPendingOrder
{
    public class CancelPendingOrderHandler : IRequestHandler<CancelPendingOrderCommand, Result<bool>>
    {
        private const string CancelReason = "Order cancelled by customer before payment.";

        private readonly IUserContext _userContext;
        private readonly IUserRepository _userRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CancelPendingOrderHandler(
            IUserContext userContext,
            IUserRepository userRepository,
            IOrderRepository orderRepository,
            IInventoryRepository inventoryRepository,
            IUnitOfWork unitOfWork)
        {
            _userContext = userContext;
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _inventoryRepository = inventoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(CancelPendingOrderCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (string.IsNullOrEmpty(clerkUserId))
            {
                return Result<bool>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);
            if (user == null)
            {
                return Result<bool>.Failure("User profile not found.", ErrorCodes.NotFound);
            }

            await _unitOfWork.BeginTransactionAsync(ct);

            try
            {
                // Lock before loading the order so the status check always sees
                // the winner of a concurrent webhook, cleanup or cancel.
                await _orderRepository.LockOrderAsync(request.OrderId, ct);

                var lockedOrder = await _orderRepository.FindByIdWithDetailsAsync(request.OrderId, ct);
                if (lockedOrder == null || lockedOrder.UserId != user.Id)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return Result<bool>.Failure("Order not found.", ErrorCodes.NotFound);
                }

                if (lockedOrder.Status == OrderStatus.CANCELLED)
                {
                    // Already cancelled (possibly by the cleanup worker) - idempotent.
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return Result<bool>.Success(true);
                }

                if (lockedOrder.Status != OrderStatus.PENDING)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return Result<bool>.Failure("Only pending orders can be cancelled.", ErrorCodes.Conflict);
                }

                lockedOrder.Status = OrderStatus.CANCELLED;
                lockedOrder.PaymentStatus = PaymentStatus.FAILED;
                lockedOrder.CancelReason = CancelReason;
                lockedOrder.ReservedUntil = null;

                foreach (var payment in lockedOrder.Payments.Where(p => p.Status == PaymentStatus.PENDING))
                {
                    payment.Status = PaymentStatus.FAILED;
                    payment.FailureReason = CancelReason;
                    payment.UpdatedAt = DateTimeOffset.UtcNow;
                }

                await _orderRepository.AddStatusHistoryAsync(new OrderStatusHistory
                {
                    Id = Guid.NewGuid(),
                    OrderId = lockedOrder.Id,
                    Status = OrderStatus.CANCELLED,
                    Notes = "Customer cancelled before payment; reserved stock released.",
                    CreatedBy = user.Id,
                    CreatedByClerkId = clerkUserId,
                    CreatedAt = DateTimeOffset.UtcNow
                }, ct);

                foreach (var item in lockedOrder.OrderItems.Where(i => i.InventoryId.HasValue))
                {
                    await _inventoryRepository.ReleaseReservedStockAsync(
                        item.InventoryId!.Value,
                        item.Quantity,
                        ct);
                }

                await _orderRepository.UpdateAsync(lockedOrder, ct);
                await _unitOfWork.CommitAsync(ct);

                return Result<bool>.Success(true);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                throw;
            }
        }
    }
}
