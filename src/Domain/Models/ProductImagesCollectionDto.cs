using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class ProductImagesCollectionDto
    {
        public Guid Id { get; set; } // Product Id
        public string Name { get; set; } // Product Name
        public List<ProductImageDto> Images { get; set; } = new List<ProductImageDto>();
    }
}
