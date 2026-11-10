using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
    public enum OrderStatus
    {
        PENDING = 1,
        CONFIRMED = 2,
        PROCESSING = 3,
        SHIPPED = 4,
        DELIVERED = 5,
        CANCELLED = 6,
        RETURNED = 7,
        REFUNDED = 8
    }
}
