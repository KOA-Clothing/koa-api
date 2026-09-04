using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Domain.Models.ClerkEvents.Users
{
    public class ClerkUserPayload
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("first_name")]
        public string? FirstName { get; set; }

        [JsonPropertyName("last_name")]
        public string? LastName { get; set; }

        [JsonPropertyName("email_addresses")]
        public List<ClerkEmailAddress> EmailAddresses { get; set; } = [];

        [JsonPropertyName("primary_email_address_id")]
        public string? PrimaryEmailAddressId { get; set; }

        [JsonPropertyName("password_enabled")]
        public bool PasswordEnabled { get; set; }
    }

    public class ClerkEmailAddress
    {
        [JsonPropertyName("email_address")]
        public string EmailAddress { get; set; } = string.Empty;
    }
}
