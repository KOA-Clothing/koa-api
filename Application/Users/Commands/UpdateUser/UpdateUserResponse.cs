using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.UpdateUser
{
    public class UpdateUserResponse
    {
        public string ClerkId { get; set; }
        public Guid UserId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
