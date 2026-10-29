using Amazon.S3;
using Amazon.S3.Model;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class StorageService : IStorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _serviceUrl;

        public StorageService(IAmazonS3 s3Client, IConfiguration config)
        {
            _s3Client = s3Client;

            var serviceUrl = config["Storage:ServiceUrl"];
            if (string.IsNullOrWhiteSpace(serviceUrl))
            {
                throw new InvalidOperationException("Storage:ServiceUrl is not configured.");
            }

            _serviceUrl = serviceUrl.TrimEnd('/');
        }

        public Task<string> GetSignedUploadUrl(string bucketName, string filePath)
        {
            var request = new GetPreSignedUrlRequest
            {
                BucketName = bucketName,
                Key = filePath,
                Verb = HttpVerb.PUT,
                Expires = DateTime.UtcNow.AddMinutes(15) // Expire the link in 15 mins
            };

            var url = _s3Client.GetPreSignedURL(request);

            // Wrap the synchronous result in a Task to satisfy the interface
            return Task.FromResult(url);
        }

        public string GetPublicUrl(string bucketName, string filePath)
        {
            // Because ForcePathStyle is true, public URLs follow this pattern:
            // https://[service-url]/[bucket-name]/[file-path]
            return $"{_serviceUrl}/{bucketName}/{filePath}";
        }

        public async Task DeleteImageAsync(string url, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(url))
                return;

            var uri = new Uri(url);

            // Remove the leading slash from the path
            var absolutePath = Uri.UnescapeDataString(uri.AbsolutePath).TrimStart('/');

            // In Path-Style S3, the first segment is the bucket name, the rest is the file path
            var firstSlashIndex = absolutePath.IndexOf('/');
            if (firstSlashIndex < 0)
                throw new ArgumentException("Could not determine bucket and file path from the URL.", nameof(url));

            var bucketName = absolutePath.Substring(0, firstSlashIndex);
            var filePath = absolutePath.Substring(firstSlashIndex + 1);

            var deleteRequest = new DeleteObjectRequest
            {
                BucketName = bucketName,
                Key = filePath
            };

            await _s3Client.DeleteObjectAsync(deleteRequest, ct);
        }
    }
}
