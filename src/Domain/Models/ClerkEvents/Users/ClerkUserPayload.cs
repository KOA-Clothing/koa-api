using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Domain.Models.ClerkEvents.Users
{
    public class ClerkUserPayload
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("first_name")]
        public string? FirstName { get; set; }

        [JsonPropertyName("last_name")]
        public string? LastName { get; set; }

        [JsonPropertyName("image_url")]
        public string? ProfileImageUrl { get; set; }

        [JsonPropertyName("email_addresses")]
        public List<ClerkEmailAddress> EmailAddresses { get; set; } = [];

        [JsonPropertyName("primary_email_address_id")]
        public string? PrimaryEmailAddressId { get; set; }

        [JsonPropertyName("password_enabled")]
        public bool PasswordEnabled { get; set; }

        [JsonPropertyName("external_accounts")]
        public List<ClerkExternalAccount> ExternalAccounts { get; set; } = new();
    }

    public class ClerkEmailAddress
    {
        [JsonPropertyName("email_address")]
        public string EmailAddress { get; set; } = string.Empty;
    }

    public class ClerkExternalAccount
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("provider")]
        public SsoProvider Provider { get; set; }

        [JsonPropertyName("provider_user_id")]
        public required string ProviderUserId { get; set; }

        [JsonPropertyName("email_address")]
        public required string EmailAddress { get; set; }
    }
}
