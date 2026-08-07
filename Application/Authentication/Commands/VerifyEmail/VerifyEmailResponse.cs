using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Commands.VerifyEmail
{
    public class VerifyEmailResponse
    {
        public string Email { get; set; } = string.Empty;
        public bool IsVerified { get; set; } 
        public DateTimeOffset? VerifiedAt { get; set; }
    }
}
