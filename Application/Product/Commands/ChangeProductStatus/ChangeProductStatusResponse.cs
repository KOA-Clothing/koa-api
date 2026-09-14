using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductStatus
{
    public class ChangeProductStatusResponse
    {
        public Guid ProductId { get; set; }
        public ProductStatus NewProductStatus { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
