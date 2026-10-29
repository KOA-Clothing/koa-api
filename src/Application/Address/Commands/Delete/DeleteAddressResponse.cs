using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Address.Commands.Delete
{
    public class DeleteAddressResponse
    {
        public Guid AddressId { get; set; } = Guid.Empty;
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
