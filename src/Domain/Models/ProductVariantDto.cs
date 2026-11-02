using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class ProductVariantDto
    {
        public Guid Id { get; set; } // Product Variant Id
        public Guid ProductId { get; set; }
        public required ColorDto Color { get; set; }
        public ClothingSize Size { get; set; }
        public required string Sku { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
