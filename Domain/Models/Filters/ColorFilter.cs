using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Filters
{
    public record ColorFilter
    {
        public Guid? ColorId { get; init; }
        public bool? IsActive { get; init; }

        public static readonly ColorFilter None = new ColorFilter();
    }
}
