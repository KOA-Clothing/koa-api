using Domain.Helpers;
using Domain.Interfaces.Clerk;
using Domain.Models.ClerkEvents;
using Domain.Models.ClerkEvents.Sessions;
using Domain.Models.ClerkEvents.Users;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Infrastructure.Clerk
{
    public class ClerkWebhookDispatcher : IClerkWebhookDispatcher
    {
        public IClerkWebhookEvent? ParseEvent(string payload)
        {
            using var document = JsonDocument.Parse(payload);
            if (!document.RootElement.TryGetProperty("type", out var typeElement))
            {
                return null;
            }

            var type = typeElement.GetString();
            var options = new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true,
                Converters = { new SsoProviderJsonConverter() }
            };

            return type switch
            {
                // Group related event types that share the same payload structure
                "user.created" or "user.updated" or "user.deleted" =>
                    JsonSerializer.Deserialize<ClerkWebhookEvent<ClerkUserPayload>>(payload, options),

                "session.created" or "session.ended" or "session.pending" or "session.revoked" or "session.removed" =>
                    JsonSerializer.Deserialize<ClerkWebhookEvent<ClerkSessionPayload>>(payload, options),

                _ => null // Return null for unhandled events
            };
        }
    }
}
