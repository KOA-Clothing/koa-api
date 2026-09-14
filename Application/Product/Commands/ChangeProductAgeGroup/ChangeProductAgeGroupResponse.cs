using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductAgeGroup
{
    public class ChangeProductAgeGroupResponse
    {
        public Guid ProductId { get; set; }
        public AgeGroup NewAgeGroup { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
