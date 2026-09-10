using Domain.Interfaces;
using Supabase;
using Supabase.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class SupabaseStorageService : ISupabaseStorageService
    {
        private readonly Supabase.Client _supabaseClient;

        public SupabaseStorageService(Supabase.Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        public async Task<UploadSignedUrl> GetSignedUploadUrlAsync(string bucketName, string filePath)
        {
            var signedUrl = await _supabaseClient.Storage
                .From(bucketName)
                .CreateUploadSignedUrl(filePath);

            return signedUrl;
        }

        public string GetPublicUrl(string bucketName, string filePath)
        {
            return _supabaseClient.Storage
                .From(bucketName)
                .GetPublicUrl(filePath);
        }

        public async Task DeleteImageAsync(string url, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(url))
                return;

            var uri = new Uri(url);
            var absolutePath = Uri.UnescapeDataString(uri.AbsolutePath);

            const string marker = "/object/public/";
            var markerIndex = absolutePath.IndexOf(marker, StringComparison.OrdinalIgnoreCase);

            if (markerIndex < 0)
                throw new ArgumentException("The provided URL is not a valid Supabase public storage URL.", nameof(url));

            var pathAfterMarker = absolutePath.Substring(markerIndex + marker.Length);

            var firstSlashIndex = pathAfterMarker.IndexOf('/');
            if (firstSlashIndex < 0)
                throw new ArgumentException("Could not determine bucket and file path from the URL.", nameof(url));

            var bucketName = pathAfterMarker.Substring(0, firstSlashIndex);
            var filePath = pathAfterMarker.Substring(firstSlashIndex + 1);

            await _supabaseClient.Storage
                .From(bucketName)
                .Remove(new List<string> { filePath });
        }
    }
}
