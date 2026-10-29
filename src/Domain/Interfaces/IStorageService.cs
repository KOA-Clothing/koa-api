using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IStorageService
    {
        Task<string> GetSignedUploadUrl(string bucketName, string filePath);
        string GetPublicUrl(string bucketName, string filePath);
        Task DeleteImageAsync(string url, CancellationToken ct = default);
    }
}
