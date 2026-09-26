using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Filters
{
    public record ProductFilter
    {
        public Guid? ProductId { get; init; }
        public Gender? Gender { get; init; }
        public AgeGroup? AgeGroup { get; init; }
        public ProductStatus? Status { get; init; }
        public bool? IsActive { get; init; }
        public bool? IsFeatured { get; init; }

        public static readonly ProductFilter None = new ProductFilter();
    }
}
