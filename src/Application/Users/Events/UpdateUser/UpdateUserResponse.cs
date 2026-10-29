using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Events.UpdateUser
{
    public class UpdateUserResponse
    {
        public string ClerkId { get; set; }
        public Guid UserId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PasswordEnabled { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
