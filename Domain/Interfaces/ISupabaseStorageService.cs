using Supabase.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface ISupabaseStorageService
    {
        Task<UploadSignedUrl> GetSignedUploadUrlAsync(string bucketName, string filePath);
        string GetPublicUrl(string bucketName, string filePath);
        Task DeleteImageAsync(string url, CancellationToken ct = default);
    }
}
