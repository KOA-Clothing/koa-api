using Amazon.Runtime.Internal;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Payments.Commands.ProcessPayHereWebhook
{
    public record ProcessPayHereWebhookCommand(
        string MerchantId,
        string OrderId,
        string PaymentId,
        string PayhereAmount,
        string PayhereCurrency,
        int StatusCode,
        string Md5Sig,
        string? Method,
        string? StatusMessage,
        string? CardNo,
        string? CustomerToken,
        string RawPayload
        ) : IRequest<bool>;
}
