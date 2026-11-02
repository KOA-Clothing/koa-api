using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class ProductVariantsCollectionDto
    {
        public Guid Id { get; set; } // Product Id
        public required string Name { get; set; } // Product Name
        public List<ProductVariantDto> Variants { get; set; } = new List<ProductVariantDto>();
    }
}
