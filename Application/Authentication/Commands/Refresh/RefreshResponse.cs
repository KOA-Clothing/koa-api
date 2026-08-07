using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Commands.Refresh
{
    public class RefreshResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public DateTimeOffset AccessTokenExpiry { get; set; }
    }
}
