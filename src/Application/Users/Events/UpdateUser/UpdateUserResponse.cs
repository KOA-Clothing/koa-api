using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Events.UpdateUser
{
    public class UpdateUserResponse
    {
        public required string ClerkId { get; set; }
        public Guid UserId { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string PasswordEnabled { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
