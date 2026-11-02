using Domain.Models.ClerkEvents.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Events.CreateUser
{
    public class CreateUserResponse
    {
        public required string ClerkId { get; set; }
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string RoleName { get; set; }
        public bool PasswordEnabled { get; set; }
        public List<ExternalAccountDto> ExternalAccounts { get; set; } = new List<ExternalAccountDto>();
    }
}
