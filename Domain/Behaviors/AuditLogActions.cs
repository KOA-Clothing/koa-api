using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Behaviors
{
    public static class AuditLogActions
    {
        public const string UserLoggedin = "User Logged in";
        public const string UserRegistered = "New User Registered";
        public const string TokenRefreshed = "New Access Token Issued";
    }
}
