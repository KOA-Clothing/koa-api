using Domain.Behaviors;
using Domain.Configurations;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Application.Authentication.Commands.Refresh
{
    public class RefreshHandler : IRequestHandler<RefreshCommand, Result<RefreshResponse>>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepo;
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly ISha256HashingService _sha256HashingService;
        private readonly JwtSettings _jwtSettings;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserContext _userContext;

        public RefreshHandler(
            IRefreshTokenRepository refreshTokenRepo,
            IUserRepository userRepository,
            ITokenService tokenService,
            ISha256HashingService sha256HashingService,
            IOptions<JwtSettings> jwtOptions,
            IAuditLogRepository auditLogRepository,
            IUserContext userContext
            )
        {
            _refreshTokenRepo = refreshTokenRepo;
            _userRepository = userRepository;
            _sha256HashingService = sha256HashingService;
            _tokenService = tokenService;
            _jwtSettings = jwtOptions.Value;
            _auditLogRepository = auditLogRepository;
            _userContext = userContext;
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

            if (user == null || !user.IsActive || user.DeletedAt != null)
            {
                return Result<RefreshResponse>.Failure("User not found or inactive.", ErrorCodes.UserNotFound);
            }

            var newAccessToken = _tokenService.GenerateAccessToken(user);

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                Email = user.Email,
                RefresTokenId = storedToken.Id,
                AccessToken = newAccessToken,
                AccessTokenExpiry = DateTimeOffset.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Action = AuditLogActions.TokenRefreshed,
                EntityId = storedToken.Id,
                Values = auditLogValues,
                Description = $"User {user.Email} refreshed their access token.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<RefreshResponse>.Success(new RefreshResponse
            {
                AccessToken = newAccessToken,
                AccessTokenExpiry = DateTimeOffset.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes)
            });
        }
    }
}
