using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductImage.Commands.Delete
{
    public class DeleteProductImageResponse
    {
        public Guid ProductId { get; set; }
        public Guid ProductImageId { get; set; }
        public DateTimeOffset DeletedAt { get; set; }
    }
}
