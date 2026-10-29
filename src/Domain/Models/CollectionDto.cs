using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class CollectionDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int ItemCount { get; set; } = 0;
        public string? CoverImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
