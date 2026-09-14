using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductGender
{
    public class ChangeProductGenderResponse
    {
        public Guid ProductId { get; set; }
        public Gender NewGender { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
