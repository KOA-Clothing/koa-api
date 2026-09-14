using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ToggleActiveStatus
{
    public class ToggleProductActiveStatusResponse
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
