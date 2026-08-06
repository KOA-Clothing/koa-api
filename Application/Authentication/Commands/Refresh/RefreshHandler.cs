using Domain.Behaviors;
using Domain.Configurations;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Commands.Refresh
{
    public class RefreshHandler : IRequestHandler<RefreshCommand, Result<RefreshResponse>>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepo;
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly ISha256HashingService _sha256HashingService;
        private readonly JwtSettings _jwtSettings;

        public RefreshHandler(
            IRefreshTokenRepository refreshTokenRepo,
            IUserRepository userRepository,
            ITokenService tokenService,
            ISha256HashingService sha256HashingService,
            IOptions<JwtSettings> jwtOptions
            )
        {
            _refreshTokenRepo = refreshTokenRepo;
            _userRepository = userRepository;
            _sha256HashingService = sha256HashingService;
            _tokenService = tokenService;
            _jwtSettings = jwtOptions.Value;
        }

        public async Task<Result<RefreshResponse>> Handle(RefreshCommand request, CancellationToken ct)
        {
            var incomingRefreshTokenHash = _sha256HashingService.ComputeHash(request.RefreshToken);

            var storedToken = await _refreshTokenRepo.GetByTokenHashAsync(incomingRefreshTokenHash, ct);

            if (storedToken == null)
            {
                return Result<RefreshResponse>.Failure("Invalid refresh token.", ErrorCodes.InvalidRefreshToken);
            }

            // Check if revoked or expired
            if (storedToken.RevokedAt != null)
            {
                return Result<RefreshResponse>.Failure("Refresh token revoked.", ErrorCodes.InvalidRefreshToken);
            }
            if (storedToken.ExpiresAt < DateTimeOffset.UtcNow)
            {
                return Result<RefreshResponse>.Failure("Refresh token expired.", ErrorCodes.TokenExpired);
            }

            var user = await _userRepository.GetByEmailAsync(storedToken.User.Email, ct);

            if (user == null || !user.IsActive)
            {
                return Result<RefreshResponse>.Failure("User not found or inactive.", ErrorCodes.UserNotFound);
            }

            storedToken.RevokedAt = DateTimeOffset.UtcNow;

            var newAccessToken = _tokenService.GenerateAccessToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken();
            var newRefreshTokenHash = _sha256HashingService.ComputeHash(newRefreshToken);

            var newTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                TokenHash = newRefreshTokenHash,
                UserId = user.Id,
                IpAddress = request.IpAddress,
                ExpiresAt = DateTimeOffset.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays),
                CreatedAt = DateTimeOffset.UtcNow,
                RevokedAt = null,
                ReplacedByTokenId = storedToken.Id
            };

            var revokedToken = await _refreshTokenRepo.UpdateAsync(storedToken, ct);

            if(revokedToken == null)
            {
                return Result<RefreshResponse>.Failure("Failed to revoke the old refresh token.", ErrorCodes.FailedToGenerateRefreshToken);
            }

            var newToken = await _refreshTokenRepo.AddAsync(newTokenEntity, ct);

            if (newToken == null)
            {
                return Result<RefreshResponse>.Failure("Failed to generate new refresh token.", ErrorCodes.FailedToGenerateRefreshToken);
            }

            return Result<RefreshResponse>.Success(new RefreshResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                RefreshTokenExpiry = newTokenEntity.ExpiresAt,
                AccessTokenExpiry = DateTimeOffset.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes)
            });
        }
    }
}
