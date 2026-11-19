using Domain.Behaviors;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace Application.Payments.Commands.ProcessPayHereWebhook
{
    public class ProcessPayHereWebhookHandler : IRequestHandler<ProcessPayHereWebhookCommand, bool>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IPaymentService _paymentService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly string _merchantId;
        private readonly string _merchantSecret;

        public ProcessPayHereWebhookHandler(
            IOrderRepository orderRepository,
            IPaymentRepository paymentRepository,
            IInventoryRepository inventoryRepository,
            IPaymentService paymentService,
            IUnitOfWork unitOfWork,
            IConfiguration config)
        {
            _orderRepository = orderRepository;
            _paymentRepository = paymentRepository;
            _inventoryRepository = inventoryRepository;
            _paymentService = paymentService;
            _unitOfWork = unitOfWork;
            _merchantId = config["PayHere:MerchantId"]!;
            _merchantSecret = config["PayHere:MerchantSecret"]!;
        }

        public async Task<bool> Handle(ProcessPayHereWebhookCommand request, CancellationToken ct)
        {
            // Verify against the raw form values before any parsing/normalisation.
            var isValid = _paymentService.VerifyWebhookSignature(
                _merchantId,
                _merchantSecret,
                request.OrderId,
                request.PayhereAmount,
                request.PayhereCurrency,
                request.StatusCode,
                request.Md5Sig);

            if (!isValid || !Guid.TryParse(request.OrderId, out var orderGuid))
            {
                return false;
            }

            if (!decimal.TryParse(request.PayhereAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out var payhereAmount))
            {
                return false;
            }

            var paymentStatus = request.StatusCode switch
            {
                2 => PaymentStatus.COMPLETED,
                0 => PaymentStatus.PENDING,
                -1 or -2 => PaymentStatus.FAILED,
                -3 => PaymentStatus.REFUNDED,
                _ => PaymentStatus.PENDING,
            };

            Order order;

            await _unitOfWork.BeginTransactionAsync(ct);

            try
            {
                // Serialise concurrent notifications for the same order.
                await _orderRepository.LockOrderAsync(orderGuid, ct);

                var lockedOrder = await _orderRepository.FindByIdWithDetailsAsync(orderGuid, ct);
                if (lockedOrder == null)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return false;
                }

                if (lockedOrder.PaymentStatus == PaymentStatus.COMPLETED)
                {
                    // Idempotency: a completed order has already had stock confirmed
                    // and history written. Repeated notifications are a no-op.
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return true;
                }

                if (payhereAmount != lockedOrder.TotalAmount
                    || !string.Equals(request.PayhereCurrency, "LKR", StringComparison.OrdinalIgnoreCase))
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return false;
                }

                order = lockedOrder;

                var payment = await _paymentRepository.FindByGatewayTransactionIdAsync(request.PaymentId, ct);
                if (payment != null && payment.OrderId != order.Id)
                {
                    payment = null;
                }

                // Reuse the initial PENDING payment (or a prior attempt for the
                // same gateway id) instead of inserting a duplicate row.
                payment ??= order.Payments.FirstOrDefault(p => p.GatewayTransactionId == request.PaymentId)
                            ?? order.Payments.FirstOrDefault(p => p.GatewayTransactionId == null);

                if (payment == null)
                {
                    payment = new Payment
                    {
                        Id = Guid.NewGuid(),
                        OrderId = order.Id,
                        Amount = payhereAmount,
                        Currency = request.PayhereCurrency,
                        GatewayProvider = "payhere",
                        Method = PaymentMethod.CARD,
                        CreatedAt = DateTimeOffset.UtcNow,
                    };

                    await _paymentRepository.AddAsync(payment, ct);
                }

                if (!order.Payments.Any(p => p.Id == payment.Id))
                {
                    order.Payments.Add(payment);
                }

                payment.GatewayTransactionId = request.PaymentId;
                payment.GatewayStatusCode = request.StatusCode;
                payment.GatewayMessage = request.StatusMessage;
                payment.PaymentChannel = request.Method;
                payment.MaskedCardNo = request.CardNo;
                payment.GatewayResponse = request.RawPayload;
                payment.Status = paymentStatus;
                payment.UpdatedAt = DateTimeOffset.UtcNow;

                if (paymentStatus == PaymentStatus.COMPLETED)
                {
                    payment.PaidAt = DateTimeOffset.UtcNow;
                    order.PaymentStatus = PaymentStatus.COMPLETED;

                    if (order.Status == OrderStatus.CANCELLED)
                    {
                        // The reservation expired before PayHere notified us. Stock
                        // was already released, so do not deduct it again or move the
                        // order into processing - flag it for manual follow-up.
                        await _orderRepository.AddStatusHistoryAsync(new OrderStatusHistory
                        {
                            Id = Guid.NewGuid(),
                            OrderId = order.Id,
                            Status = OrderStatus.CANCELLED,
                            Notes = "Payment received after the reservation window expired. " +
                                    "Manual fulfillment check or refund required.",
                            CreatedAt = DateTimeOffset.UtcNow
                        }, ct);
                    }
                    else
                    {
                        order.Status = OrderStatus.PROCESSING;
                        order.ReservedUntil = null;

                        foreach (var item in order.OrderItems.Where(i => i.InventoryId.HasValue))
                        {
                            await _inventoryRepository.ConfirmReservedStockAsync(
                                item.InventoryId!.Value,
                                item.Quantity,
                                ct);
                        }

                        await _orderRepository.AddStatusHistoryAsync(new OrderStatusHistory
                        {
                            Id = Guid.NewGuid(),
                            OrderId = order.Id,
                            Status = OrderStatus.PROCESSING,
                            Notes = "Payment completed via PayHere. Reserved stock confirmed.",
                            CreatedAt = DateTimeOffset.UtcNow
                        }, ct);
                    }
                }
                else if (paymentStatus == PaymentStatus.FAILED)
                {
                    payment.FailureReason = request.StatusMessage;
                    order.PaymentStatus = PaymentStatus.FAILED;
                    // Keep the order PENDING so the customer can retry while the
                    // reservation window is still open.
                    order.Status = OrderStatus.PENDING;
                }

                await _orderRepository.UpdateAsync(order, ct);
                await _unitOfWork.CommitAsync(ct);

                return true;
            }
            catch
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                throw;
            }
        }
    }
}
