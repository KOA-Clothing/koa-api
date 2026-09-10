using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.Delete
{
    public class DeleteColorResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
