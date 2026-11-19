using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Payments.Queries.GetCheckoutHash
{
    public class GetCheckoutHashResponse
    {
        public string MerchantId { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;
        public decimal Amount { get; set; } 
        public string OrderId { get; set; } = string.Empty;
    }
}
