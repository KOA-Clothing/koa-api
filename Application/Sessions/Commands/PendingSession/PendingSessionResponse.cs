using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Sessions.Commands.PendingSession
{
    public class PendingSessionResponse
    {
        public string ClerkSessionId { get; set; } = string.Empty;
        public string ClerkUserId { get; set; } = string.Empty;
        public string ClerkClientId { get; set; } = string.Empty;
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
