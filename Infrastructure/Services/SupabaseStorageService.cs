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
    }
}
