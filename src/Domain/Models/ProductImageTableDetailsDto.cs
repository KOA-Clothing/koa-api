using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class ProductImageTableDetailsDto
    {
        public Guid Id { get; set; } // Product Id
        public required string Name { get; set; } // Product Name
        public int TotalImages { get; set; }
        public int TotalVariants { get; set; }
        public List<ColorDto> AvailableColors { get; set; } = new List<ColorDto>();
    }
}
