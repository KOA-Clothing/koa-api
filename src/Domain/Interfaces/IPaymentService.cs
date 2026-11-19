using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IPaymentService
    {
        string GenerateCheckoutHash(string merchantId, string merchantSecret, string orderId, decimal amount, string currency);
        public bool VerifyWebhookSignature(string merchantId, string merchantSecret, string orderId, string payhereAmount, string payhereCurrency, int statusCode, string receivedMd5Sig);
    }
}
