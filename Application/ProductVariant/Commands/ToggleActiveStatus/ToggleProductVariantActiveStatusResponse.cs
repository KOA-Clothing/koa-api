using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Commands.ToggleActiveStatus
{
    public class ToggleProductVariantActiveStatusResponse
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
