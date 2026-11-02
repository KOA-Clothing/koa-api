using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Infrastructure.Health;

public sealed class S3HealthCheck : IHealthCheck
{
    private const string CacheKey = "s3-health-check-result";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(60);

    private readonly IAmazonS3 _s3Client;
    private readonly IMemoryCache _cache;
    private readonly string _bucketName;

    public S3HealthCheck(
        IAmazonS3 s3Client,
        IConfiguration configuration,
        IMemoryCache cache)
    {
        _s3Client = s3Client;
        _cache = cache;
        _bucketName = configuration["Storage:BucketName"] ?? "koa-images";
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CacheKey, out var cached) && cached is HealthCheckResult cachedResult)
        {
            return cachedResult;
        }

        HealthCheckResult result;

        try
        {
            // ListObjectsV2 with MaxKeys = 1 is a lightweight way to verify 
            // both network connectivity and bucket access permissions.
            var request = new ListObjectsV2Request
            {
                BucketName = _bucketName,
                MaxKeys = 1
            };

            await _s3Client.ListObjectsV2Async(request, cancellationToken);

            result = HealthCheckResult.Healthy("S3 bucket is accessible.");
        }
        catch (Exception ex)
        {
            result = HealthCheckResult.Unhealthy($"S3 health check failed: {ex.Message}", ex);
        }

        _cache.Set(CacheKey, result, CacheDuration);
        return result;
    }
}