using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class OrderNumberGenerator : IOrderNumberGenerator
    {
        public string GenerateOrderNumber()
        {
            // Format: ORD-YYMMDD-HHMM-XXXX (e.g., ORD-261111-1430-A7B2)
            // This is virtually collision-proof for standard e-commerce volume without requiring a DB trip.
            var now = DateTime.UtcNow;
            var timeHex = Random.Shared.Next(0, 65535).ToString("X4");
            return $"ORD-{now:yyMMdd}-{now:HHmm}-{timeHex}";
        }
    }
}
