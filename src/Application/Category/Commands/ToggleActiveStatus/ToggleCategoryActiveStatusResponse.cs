using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Commands.ToggleActiveStatus
{
    public class ToggleCategoryActiveStatusResponse
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
