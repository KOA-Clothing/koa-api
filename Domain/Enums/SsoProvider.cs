using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Domain.Enums
{
    public enum SsoProvider
    {
        [JsonPropertyName("oauth_google")]
        GOOGLE = 1,

        [JsonPropertyName("oauth_apple")] 
        APPLE = 2,

        [JsonPropertyName("oauth_microsoft")]
        MICROSOFT = 3,

        [JsonPropertyName("oauth_linkedin")]
        LINKEDIN = 4,

        [JsonPropertyName("oauth_github")]
        GITHUB = 5,

        [JsonPropertyName("oauth_facebook")]
        FACEBOOK = 6,
    }
}
