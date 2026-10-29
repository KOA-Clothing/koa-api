using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Net.Http;

namespace Infrastructure.Health;

/// <summary>
/// Readiness check for Clerk. It first validates required configuration and
/// then performs a lightweight HTTP probe against Clerk's health endpoint.
/// </summary>
public sealed class ClerkHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public ClerkHealthCheck(IConfiguration configuration, HttpClient httpClient)
    {
        _configuration = configuration;
        _httpClient = httpClient;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var authority = _configuration["Clerk:Authority"];
        var secretKey = _configuration["Clerk:SecretKey"];

        if (string.IsNullOrWhiteSpace(authority))
        {
            return HealthCheckResult.Unhealthy("Clerk:Authority is not configured.");
        }

        if (string.IsNullOrWhiteSpace(secretKey))
        {
            return HealthCheckResult.Unhealthy("Clerk:SecretKey is not configured.");
        }

        try
        {
            using var response = await _httpClient.GetAsync("health", cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return HealthCheckResult.Healthy(
                    $"Clerk responded with {(int)response.StatusCode}.");
            }

            return HealthCheckResult.Unhealthy(
                $"Clerk returned {(int)response.StatusCode} {response.ReasonPhrase}.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Clerk health check failed.", ex);
        }
    }
}