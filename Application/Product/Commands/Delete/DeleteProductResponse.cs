using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.Delete
{
    public class DeleteProductResponse
    {
        public Guid ProductId { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
