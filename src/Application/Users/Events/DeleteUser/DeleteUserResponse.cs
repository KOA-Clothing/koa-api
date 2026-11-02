using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Events.DeleteUser
{
    public class DeleteUserResponse
    {
        public required string ClerkId { get; set; }
        public Guid UserId { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
