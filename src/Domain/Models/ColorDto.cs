using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class ColorDto
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public string? HexCode { get; set; }
        public string? SwatchImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
