using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class PhoneNumberDto
    {
        public Guid Id { get; set; }
        public required string Label { get; set; }
        public required string PhoneNumber { get; set; }
        public string? CountryCode { get; set; }
        public PhoneNumberType Type { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVerified { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
