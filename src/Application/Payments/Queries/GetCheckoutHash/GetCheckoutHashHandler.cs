using Domain.Behaviors;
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
        private readonly IPaymentService _paymentService;
        private readonly IOrderRepository _orderRepository;
        private readonly IConfiguration _configuration;
        private readonly string _merchantId;
        private readonly string _merchantSecret;

        public GetCheckoutHashHandler(
            IUserContext userContext,
            IPaymentService paymentService,
            IOrderRepository orderRepository,
            IConfiguration configuration)
        {
            _userContext = userContext;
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

            var order = await _orderRepository.FindByIdAsync(request.OrderId, ct);
            if(order == null)
            {
                return Result<GetCheckoutHashResponse>.Failure("Order not found.", ErrorCodes.NotFound);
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
