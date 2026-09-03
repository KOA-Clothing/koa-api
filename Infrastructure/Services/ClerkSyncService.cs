using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Services
{
    public class ClerkSyncService : IClerkSyncService
    {
        private readonly HttpClient _httpClient;

        public ClerkSyncService(
            HttpClient httpClient, 
            IConfiguration configuration
            )
        {
            _httpClient = httpClient;
            var secretKey = configuration["Clerk:SecretKey"]; // Use the secret key, not the webhook secret

            _httpClient.BaseAddress = new Uri("https://api.clerk.com/v1/");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", secretKey);
        }

        public async Task SetUserMetadataAsync(string clerkId, string roleName, bool onboardingStatus, CancellationToken ct = default)
        {
            var payload = new
            {
                public_metadata = new { role = roleName.ToLowerInvariant() },
                onboarding_complete = onboardingStatus,
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PatchAsync($"users/{clerkId}/metadata", content, ct);

            response.EnsureSuccessStatusCode();
        }
    }
}
