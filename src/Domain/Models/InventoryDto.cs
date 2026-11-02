using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class InventoryDto
    {
        public Guid Id { get; set; } // Inventory Id
        public Guid ProductId { get; set; } // Product Id
        public required string ProductName { get; set; } // Product Name
        public required ProductVariantDto Variant { get; set; } // Product Variant
        public int Quantity { get; set; }
        public int ReservedQuantity { get; set; } //for orders or any other purpose
        public int? LowStockThreshold { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
