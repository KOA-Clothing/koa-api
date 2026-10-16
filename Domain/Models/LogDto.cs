using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Nodes;

namespace Domain.Models
{
    public class LogDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string? ClerkUserId { get; set; }
        public string Email { get; set; }
        public string Action { get; set; }
        public JsonNode? Values { get; set; }
        public string Description { get; set; }
        public string IpAddress { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
