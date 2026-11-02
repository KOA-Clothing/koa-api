using Domain.Entities;
using Domain.Enums;
using Domain.Models.ClerkEvents.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class UserProfileDto
    {
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public bool PasswordEnabled { get; set; }
        public required string ProfileImageUrl { get; set; }
        public required List<AddressDto> Addresses { get; set; }
        public required List<PhoneNumberDto> PhoneNumbers { get; set; }
        public List<ExternalAccountDto> ExternalAccounts { get; set; } = new();
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
