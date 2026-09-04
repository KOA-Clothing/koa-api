using Domain.Models.ClerkEvents.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Events.CreateUser
{
    public class CreateUserResponse
    {
        public string ClerkId { get; set; }
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string RoleName { get; set; }
        public bool PasswordEnabled { get; set; }
        public List<ExternalAccountDto> ExternalAccounts { get; set; }
    }
}
