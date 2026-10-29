using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Commands.ChangeDefault
{
    public class ChangeDefaultPhoneNumberResponse
    {
        public Guid PhoneNumberId { get; set; } = Guid.Empty;
        public bool IsDefault { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
