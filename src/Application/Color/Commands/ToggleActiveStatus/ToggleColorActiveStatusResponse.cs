using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.ToggleActiveStatus
{
    public class ToggleColorActiveStatusResponse
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
