using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.Delete
{
    public class DeleteColorResponse
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
