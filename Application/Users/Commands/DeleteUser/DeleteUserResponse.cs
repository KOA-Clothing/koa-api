using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.DeleteUser
{
    public class DeleteUserResponse
    {
        public string ClerkId { get; set; }
        public Guid UserId { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
