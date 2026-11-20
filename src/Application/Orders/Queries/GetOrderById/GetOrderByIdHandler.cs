using Application.Orders;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;

namespace Application.Orders.Queries.GetOrderById
{
    public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IUserRepository _userRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IAddressRepository _addressRepository;

        public GetOrderByIdHandler(
            IUserContext userContext,
            IUserRepository userRepository,
            IOrderRepository orderRepository,
            IAddressRepository addressRepository)
        {
            _userContext = userContext;
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _addressRepository = addressRepository;
        }

        public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (string.IsNullOrEmpty(clerkUserId))
            {
                return Result<OrderDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);
            if (user == null)
            {
                return Result<OrderDto>.Failure("User profile not found.", ErrorCodes.NotFound);
            }

            var order = await _orderRepository.FindByIdWithDetailsAsync(request.OrderId, ct);
            // Same 404 for "missing" and "not yours" so an order id cannot be
            // probed for existence.
            if (order == null || order.UserId != user.Id)
            {
                return Result<OrderDto>.Failure("Order not found.", ErrorCodes.NotFound);
            }

            var address = await _addressRepository.GetByIdAsync(order.AddressId, ct);
            if (address == null)
            {
                return Result<OrderDto>.Failure("Order delivery address not found.", ErrorCodes.NotFound);
            }

            return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order, address));
        }
    }
}
