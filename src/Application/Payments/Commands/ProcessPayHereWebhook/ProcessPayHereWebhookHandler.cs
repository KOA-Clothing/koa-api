using Application.Payments.Queries.GetCheckoutHash;
using Domain.Behaviors;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Payments.Commands.ProcessPayHereWebhook
{
    public class ProcessPayHereWebhookHandler : IRequestHandler<ProcessPayHereWebhookCommand, bool>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IPaymentService _paymentService;
        private readonly string _merchantId;
        private readonly string _merchantSecret;

        public ProcessPayHereWebhookHandler(
            IOrderRepository orderRepository,
            IPaymentRepository paymentRepository,
            IPaymentService paymentService,
            IConfiguration config
            )
        {
            _orderRepository = orderRepository;
            _paymentRepository = paymentRepository;
            _paymentService = paymentService;
            _merchantId = config["PayHere:MerchantId"]!;
            _merchantSecret = config["PayHere:MerchantSecret"]!;
        }

        public async Task<bool> Handle(ProcessPayHereWebhookCommand request, CancellationToken ct)
        {
            var isValid = _paymentService.VerifyWebhookSignature(
                _merchantId,
                _merchantSecret,
                request.OrderId,
                request.PayhereAmount,
                request.PayhereCurrency,
                request.StatusCode,
                request.Md5Sig);

            if (!isValid)
            {
                return false;
            }

            // 2. Parse the string back to your database Guid
            if (!Guid.TryParse(request.OrderId, out var orderGuid))
            {
                return false; // Malformed payload
            }

            var order = await _orderRepository.FindByIdAsync(orderGuid, ct);

            if (order == null)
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

            var payment = await _paymentRepository.FindByGatewayTransactionIdAsync(request.PaymentId, ct);
            if (payment == null)
            {
                payment = new Domain.Entities.Payment
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    GatewayTransactionId = request.PaymentId,
                    Amount = decimal.Parse(request.PayhereAmount),
                    Currency = request.PayhereCurrency,
                    GatewayProvider = "payhere",
                    Method = PaymentMethod.CARD,
                    Status = paymentStatus,
                    CreatedAt = DateTimeOffset.UtcNow,
                };
                await _paymentRepository.AddAsync(payment, ct);

            }

            payment.GatewayTransactionId = request.PaymentId;
            payment.GatewayStatusCode = request.StatusCode;
            payment.GatewayMessage = request.StatusMessage;
            payment.PaymentChannel = request.Method;
            payment.MaskedCardNo = request.CardNo;
            payment.Status = paymentStatus;
            payment.GatewayResponse = request.RawPayload;

            if (paymentStatus == PaymentStatus.COMPLETED)
            {
                payment.PaidAt = DateTimeOffset.UtcNow;
                order.PaymentStatus = PaymentStatus.COMPLETED;
                order.Status = OrderStatus.PROCESSING;
            }
            else if (paymentStatus == PaymentStatus.FAILED)
            {
                payment.FailureReason = request.StatusMessage;
                order.PaymentStatus = PaymentStatus.FAILED;
            }

            await _paymentRepository.UpdateAsync(payment, ct);

            return true;
        }
    }
}
