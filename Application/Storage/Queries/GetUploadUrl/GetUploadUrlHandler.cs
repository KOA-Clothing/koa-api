using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Models.Storage;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Storage.Queries.GetUploadUrl
{
    public class GetUploadUrlHandler : IRequestHandler<GetUploadUrlQuery, Result<GenerateUploadUrlResponse>>
    {
        private const string BucketName = "koa-images";
        private readonly ISupabaseStorageService _storageService;
        private readonly IConfiguration _configuration;

        public GetUploadUrlHandler(
            ISupabaseStorageService storageService, 
            IConfiguration configuration)
        {
            _storageService = storageService;
            _configuration = configuration;
        }

        public async Task<Result<GenerateUploadUrlResponse>> Handle(GetUploadUrlQuery request, CancellationToken ct)
        {
            var bucketName = _configuration["Supabase:BucketName"] ?? "koa-images";

            if (string.IsNullOrWhiteSpace(request.FileName))
                return Result<GenerateUploadUrlResponse>.Failure("FileName is required.", ErrorCodes.BadRequest);

            // 1. Validate file extension (Security Check)
            var extension = Path.GetExtension(request.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (Array.IndexOf(allowedExtensions, extension) < 0)
                return Result<GenerateUploadUrlResponse>.Failure("Invalid file type.", ErrorCodes.BadRequest);

            // 2. Generate a unique file path to prevent overwriting existing files
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = string.IsNullOrWhiteSpace(request.Folder)
                ? uniqueFileName
                : $"{request.Folder.Trim('/')}/{uniqueFileName}";

            // 3. Request the presigned URL from Supabase
            var uploadUrl = await _storageService.GetSignedUploadUrlAsync(BucketName, filePath);

            // 4. Pre-compute the public URL so the frontend doesn't have to guess it
            var publicUrl = _storageService.GetPublicUrl(BucketName, filePath);

            return Result<GenerateUploadUrlResponse>.Success(new GenerateUploadUrlResponse
            {
                UploadUrl = uploadUrl.SignedUrl.ToString(),
                FilePath = filePath, // Use this for your CreateCategoryCommand
                PublicUrl = publicUrl
            });
        }
    }
}