using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.UpdateUser
{
    public class UpdateUserResponse
    {
        public Guid UserId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
    }
}
