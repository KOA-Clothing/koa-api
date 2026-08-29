using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Sessions.Commands.EndSession
{
    public class EndSessionResponse
    {
        public string ClerkSessionId { get; set; } = string.Empty;
        public string ClerkUserId { get; set; } = string.Empty;
        public string ClerkClientId { get; set; } = string.Empty;
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
