using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Filters
{
    public record CategoryFilter
    {
        public Guid? CategoryId { get; init; }
        public bool? IsActive { get; init; }

        public static readonly CategoryFilter None = new CategoryFilter();
    }
}
