using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.ToggleCollectionActiveStatus
{
    public class ToggleCollectionActiveStatusResponse
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
