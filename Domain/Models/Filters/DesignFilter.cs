using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Filters
{
    public record DesignFilter
    {
        public Guid? DesignId { get; init; }
        public bool? IsActive { get; init; }

        public static readonly DesignFilter None = new DesignFilter();
    }
}
