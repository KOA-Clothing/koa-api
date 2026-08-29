using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Domain.Models.ClerkEvents.Sessions
{
    public class ClerkSessionPayload
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("user_id")]
        public string UserId { get; set; } = string.Empty;

        [JsonPropertyName("client_id")]
        public string ClientId { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public long CreatedAt { get; set; }

        [JsonPropertyName("expire_at")]
        public long ExpireAt { get; set; }

        [JsonPropertyName("abandon_at")]
        public long? AbandonAt { get; set; }

        [JsonPropertyName("latest_activity")]
        public ClerkSessionActivity? LatestActivity { get; set; }
    }

    public class ClerkSessionActivity
    {
        [JsonPropertyName("browser_name")]
        public string? BrowserName { get; set; }

        [JsonPropertyName("browser_version")]
        public string? BrowserVersion { get; set; }

        [JsonPropertyName("device_type")]
        public string? DeviceType { get; set; }

        [JsonPropertyName("ip_address")]
        public string? IpAddress { get; set; }

        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("is_mobile")]
        public bool IsMobile { get; set; }
    }
}
