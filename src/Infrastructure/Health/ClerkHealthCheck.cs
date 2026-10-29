using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Net.Http;

namespace Infrastructure.Health;

/// <summary>
/// Readiness check for Clerk. It first validates required configuration on every
/// poll, then caches the external HTTP probe result for 60 seconds to avoid
/// rate-limiting by the SaaS provider.
/// </summary>
public sealed class ClerkHealthCheck : IHealthCheck
{
    private const string CacheKey = "clerk-health-check-result";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(60);

    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;

    public ClerkHealthCheck(
        IConfiguration configuration,
        HttpClient httpClient,
        IMemoryCache cache)
    {
        _configuration = configuration;
        _httpClient = httpClient;
        _cache = cache;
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

        if (_cache.TryGetValue(CacheKey, out var cached) && cached is HealthCheckResult cachedResult)
        {
            return cachedResult;
        }

        HealthCheckResult result;

        try
        {
            using var response = await _httpClient.GetAsync("health", cancellationToken);

            result = response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy($"Clerk responded with {(int)response.StatusCode}.")
                : HealthCheckResult.Unhealthy(
                    $"Clerk returned {(int)response.StatusCode} {response.ReasonPhrase}.");
        }
        catch (Exception ex)
        {
            result = HealthCheckResult.Unhealthy("Clerk health check failed.", ex);
        }

        _cache.Set(CacheKey, result, CacheDuration);
        return result;
    }
}