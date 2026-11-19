using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Payments
{
    public class PayHereNotifyRequest
    {
        [FromForm(Name = "merchant_id")]
        public string MerchantId { get; set; } = null!;

        [FromForm(Name = "order_id")]
        public string OrderId { get; set; } = null!;

        [FromForm(Name = "payment_id")]
        public string PaymentId { get; set; } = null!;

        [FromForm(Name = "payhere_amount")]
        public string PayhereAmount { get; set; } = null!;

        [FromForm(Name = "payhere_currency")]
        public string PayhereCurrency { get; set; } = null!;

        [FromForm(Name = "status_code")]
        public int StatusCode { get; set; }

        [FromForm(Name = "md5sig")]
        public string Md5Sig { get; set; } = null!;

        [FromForm(Name = "method")]
        public string? Method { get; set; }

        [FromForm(Name = "status_message")]
        public string? StatusMessage { get; set; }

        [FromForm(Name = "card_no")]
        public string? CardNo { get; set; }

        [FromForm(Name = "customer_token")]
        public string? CustomerToken { get; set; }
    }
}
