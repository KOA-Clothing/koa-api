using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class CollectionItemDto
    {
        public Guid Id { get; set; }
        public Guid CollectionId { get; set; }
        public Guid ProductId { get; set; }
        public ProductDto Product { get; set; } = null!;
        public DateTimeOffset CreatedAt { get; set; }
    }
}
