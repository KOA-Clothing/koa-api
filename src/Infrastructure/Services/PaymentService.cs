using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IHashingService _hashingService;

        public PaymentService(
            IHashingService hashingService
            )
        {
            _hashingService = hashingService;
        }

        public string GenerateCheckoutHash(string merchantId, string merchantSecret, string orderId, decimal amount, string currency)
        {
            // Amount must be formatted to 2 decimal places with a dot decimal
            // separator, matching the `toFixed(2)` string the browser sends.
            // Invariant culture keeps this stable on a comma-decimal server.
            string amountFormatted = amount.ToString("F2", CultureInfo.InvariantCulture);
            string hashedSecret = _hashingService.GetMd5(merchantSecret);
            return _hashingService.GetMd5($"{merchantId}{orderId}{amountFormatted}{currency}{hashedSecret}");
        }

        public bool VerifyWebhookSignature(string merchantId, string merchantSecret, string orderId, string payhereAmount, string payhereCurrency, int statusCode, string receivedMd5Sig)
        {
            string hashedSecret = _hashingService.GetMd5(merchantSecret);
            string expectedSig = _hashingService.GetMd5($"{merchantId}{orderId}{payhereAmount}{payhereCurrency}{statusCode}{hashedSecret}");

            return expectedSig.Equals(receivedMd5Sig, StringComparison.OrdinalIgnoreCase);
        }
    }
}
