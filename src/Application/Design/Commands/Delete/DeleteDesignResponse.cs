using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.Delete
{
    public class DeleteDesignResponse
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
