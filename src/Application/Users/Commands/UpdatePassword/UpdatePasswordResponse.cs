using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.UpdatePassword
{
    public class UpdatePasswordResponse
    {
        public Guid UserId { get; set; }
        public required string ClerkUserId { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
