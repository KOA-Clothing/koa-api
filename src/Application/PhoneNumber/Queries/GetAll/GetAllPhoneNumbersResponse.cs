using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Queries.GetAll
{
    public class GetAllPhoneNumbersResponse
    {
        public Guid Id { get; set; }
        public required string Label { get; set; }
        public required string PhoneNumber { get; set; }
        public required string CountryCode { get; set; }
        public required PhoneNumberType Type { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVerified { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

    }
}
