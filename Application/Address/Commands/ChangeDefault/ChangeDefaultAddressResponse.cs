using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.ChangeDefaultAddress
{
    public class ChangeDefaultAddressResponse
    {
        public Guid AddressId { get; set; } = Guid.Empty;
        public bool IsDefault { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
