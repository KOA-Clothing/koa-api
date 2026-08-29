using Domain.Interfaces.Clerk;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Domain.Models.ClerkEvents
{
    public class ClerkWebhookEvent<TData> : IClerkWebhookEvent
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public TData Data { get; set; } = default!;
    }
}
