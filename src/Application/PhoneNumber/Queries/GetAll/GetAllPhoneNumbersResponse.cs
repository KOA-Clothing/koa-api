using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Queries.GetAll
{
    public class GetAllPhoneNumbersResponse
    {
        public Guid Id { get; set; }
        public string Label { get; set; }
        public string PhoneNumber { get; set; }
        public string CountryCode { get; set; }
        public PhoneNumberType Type { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVerified { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

    }
}
