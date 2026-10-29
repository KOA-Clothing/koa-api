using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models.Storage;
using Infrastructure.Services;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Application.Storage.Queries.GetUploadUrl
{
    public class GetUploadUrlHandler : IRequestHandler<GetUploadUrlQuery, Result<GenerateUploadUrlResponse>>
    {
        private const string DefaultBucketName = "koa-images";
        private readonly IStorageService _storageService;
        private readonly IConfiguration _configuration;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserContext _userContext;

        public GetUploadUrlHandler(
            IStorageService storageService, 
            IConfiguration configuration,
            IAuditLogRepository auditLogRepository,
            IUserContext userContext
            )
        {
            _storageService = storageService;
            _configuration = configuration;
            _auditLogRepository = auditLogRepository;
            _userContext = userContext;
        }

        public async Task<Result<GenerateUploadUrlResponse>> Handle(GetUploadUrlQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (string.IsNullOrWhiteSpace(clerkUserId))
                return Result<GenerateUploadUrlResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);

            var bucketName = _configuration["Storage:BucketName"];
            if (string.IsNullOrWhiteSpace(bucketName))
                bucketName = DefaultBucketName;

            if (string.IsNullOrWhiteSpace(request.FileName))
                return Result<GenerateUploadUrlResponse>.Failure("FileName is required.", ErrorCodes.BadRequest);

            // 1. Validate file extension (Security Check)
            var extension = Path.GetExtension(request.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (Array.IndexOf(allowedExtensions, extension) < 0)
                return Result<GenerateUploadUrlResponse>.Failure("Invalid file type.", ErrorCodes.BadRequest);

            // 2. Normalise and validate the optional folder to prevent path traversal.
            var folder = request.Folder?.Trim().Trim('/', '\\');
            if (!string.IsNullOrWhiteSpace(folder))
            {
                var segments = folder.Split('/');
                var hasInvalidSegment = segments.Any(segment =>
                    string.IsNullOrWhiteSpace(segment) || segment is "." or "..");

                if (hasInvalidSegment || folder.Contains('\\') || folder.Contains(':'))
                    return Result<GenerateUploadUrlResponse>.Failure("Invalid folder.", ErrorCodes.BadRequest);
            }

            // 3. Generate a unique file path to prevent overwriting existing files
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = string.IsNullOrWhiteSpace(folder)
                ? uniqueFileName
                : $"{folder}/{uniqueFileName}";

            // 4. Request the presigned URL from Supabase
            var uploadUrl = await _storageService.GetSignedUploadUrl(bucketName, filePath);

            // 5. Pre-compute the public URL so the frontend doesn't have to guess it
            var publicUrl = _storageService.GetPublicUrl(bucketName, filePath);

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                BucketName = bucketName, 
                FileName = request.FileName,
                FilePath = filePath,
                UploadUrl = uploadUrl,
                PublicUrl = publicUrl,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.UploadUrlIssued,
                Values = auditLogValues,
                Description = $"Upload url is issued.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<GenerateUploadUrlResponse>.Success(new GenerateUploadUrlResponse
            {
                UploadUrl = uploadUrl,
                FilePath = filePath,
                PublicUrl = publicUrl
            });
        }
    }
}