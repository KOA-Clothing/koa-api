using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Commands.Update
{
    public class DeleteCategoryResponse
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
