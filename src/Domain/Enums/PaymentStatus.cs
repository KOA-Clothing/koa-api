using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
    public enum PaymentStatus
    {
        PENDING = 1,
        COMPLETED = 2,
        FAILED = 3,
        REFUNDED = 4,
        PARTIALLY_REFUNDED = 5
    }
}
