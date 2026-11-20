using Domain.Behaviors;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Payments.Queries.GetCheckoutHash
{
    internal class GetCheckoutHashHandler : IRequestHandler<GetCheckoutHashQuery, Result<GetCheckoutHashResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IUserRepository _userRepository;
        private readonly IPaymentService _paymentService;
        private readonly IOrderRepository _orderRepository;
        private readonly IConfiguration _configuration;
        private readonly string _merchantId;
        private readonly string _merchantSecret;

        public GetCheckoutHashHandler(
            IUserContext userContext,
            IUserRepository userRepository,
            IPaymentService paymentService,
            IOrderRepository orderRepository,
            IConfiguration configuration)
        {
            _userContext = userContext;
            _userRepository = userRepository;
            _paymentService = paymentService;
            _orderRepository = orderRepository;
            _configuration = configuration;
            _merchantId = _configuration["PayHere:MerchantId"]!;
            _merchantSecret = _configuration["PayHere:MerchantSecret"]!;
        }

        public async Task<Result<GetCheckoutHashResponse>> Handle(GetCheckoutHashQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<GetCheckoutHashResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);
            if (user == null)
            {
                return Result<GetCheckoutHashResponse>.Failure("User profile not found.", ErrorCodes.NotFound);
            }

            var order = await _orderRepository.FindByIdAsync(request.OrderId, ct);
            // Scope by owner: a customer must never be able to mint a payment hash
            // for somebody else's order id.
            if (order == null || order.UserId != user.Id)
            {
                return Result<GetCheckoutHashResponse>.Failure("Order not found.", ErrorCodes.NotFound);
            }

            // The hash is only for collecting a first/again payment. Re-minting it
            // for a paid or cancelled order would let a client pay twice for one
            // order, and the webhook would ignore the duplicate settlement.
            if (order.PaymentStatus == PaymentStatus.COMPLETED)
            {
                return Result<GetCheckoutHashResponse>.Failure(
                    "This order has already been paid.",
                    ErrorCodes.Conflict);
            }

            if (order.Status == OrderStatus.CANCELLED)
            {
                return Result<GetCheckoutHashResponse>.Failure(
                    "This order was cancelled. Start a new checkout instead.",
                    ErrorCodes.Conflict);
            }

            var checkoutHash = _paymentService.GenerateCheckoutHash(
                _merchantId,
                _merchantSecret,
                order.Id.ToString(),
                order.TotalAmount,
                "LKR"
            );
            return Result<GetCheckoutHashResponse>.Success(new GetCheckoutHashResponse
            {
                MerchantId = _merchantId,
                OrderId = order.Id.ToString(),
                Amount = order.TotalAmount,
                Hash = checkoutHash
            });
        }
    }
}
