using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.ToggleActiveStatus
{
    public class ToggleDesignActiveStatusResponse
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
