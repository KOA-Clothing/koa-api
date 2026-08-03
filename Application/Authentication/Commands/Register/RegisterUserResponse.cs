using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Commands.Register
{
    public class RegisterUserResponse
    {
        public Guid UserId { get; set; } = Guid.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
