using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.ClerkEvents.Users
{
    public class ExternalAccountDto
    {
        public SsoProvider Provider { get; set; }
        public string ProviderUserId { get; set; }
        public string? EmailAddress { get; set; }
    }
}
