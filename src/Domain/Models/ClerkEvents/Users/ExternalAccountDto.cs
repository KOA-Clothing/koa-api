using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Domain.Models.ClerkEvents.Users
{
    public class ExternalAccountDto
    {
        //[JsonPropertyName("provider")]
        public SsoProvider Provider { get; set; }

        //[JsonPropertyName("provider_user_id")]
        public required string ProviderUserId { get; set; }

        //[JsonPropertyName("email_address")]
        public string? EmailAddress { get; set; }
    }
}
