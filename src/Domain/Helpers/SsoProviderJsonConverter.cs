using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Domain.Helpers
{
    public class SsoProviderJsonConverter : JsonConverter<SsoProvider>
    {
        public override SsoProvider Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var rawValue = reader.GetString();

            return rawValue switch
            {
                "oauth_google" => SsoProvider.GOOGLE,
                "oauth_apple" => SsoProvider.APPLE,
                "oauth_linkedin" => SsoProvider.LINKEDIN,
                "oauth_microsoft" => SsoProvider.MICROSOFT,
                "oauth_github" => SsoProvider.GITHUB,
                "oauth_facebook" => SsoProvider.FACEBOOK,
                _ => throw new JsonException($"Unknown SSO provider: {rawValue}")
            };
        }

        public override void Write(Utf8JsonWriter writer, SsoProvider value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString().ToLowerInvariant());
        }
    }
}
