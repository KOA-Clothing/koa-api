using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Sessions.Commands.CreateSession
{
    public class CreateSessionResponse
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string ClerkSessionId { get; set; } = string.Empty;
        public string ClerkUserId { get; set; } = string.Empty;
        public string ClerkClientId { get; set; } = string.Empty;
        public SessionStatus Status { get; set; }
        public string? IpAddress { get; set; }
        public string? BrowserName { get; set; }
        public string? BrowserVersion { get; set; }
        public string? DeviceType { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public bool IsMobile { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset ExpiresAt { get; set; }
    }
}
