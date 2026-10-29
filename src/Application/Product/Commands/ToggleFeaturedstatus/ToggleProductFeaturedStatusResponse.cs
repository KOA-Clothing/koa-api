using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ToggleFeaturedstatus
{
    public class ToggleProductFeaturedStatusResponse
    {
        public Guid Id { get; set; }
        public bool IsFeatured { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
