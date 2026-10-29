using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Commands.Delete
{
    public class DeletePhoneNumberResponse
    {
        public Guid PhoneNumberId { get; set; } = Guid.Empty;
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
