using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Commands.Delete
{
    public class DeleteVariantResponse
    {
        public Guid VariantId { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
