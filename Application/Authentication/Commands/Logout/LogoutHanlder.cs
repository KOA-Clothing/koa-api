using Domain.Behaviors;
using Domain.Configurations;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using MediatR;
using System.Text.Json;

namespace Application.Authentication.Commands.Logout
{
    public class LogoutHanlder : IRequestHandler<LogoutCommand, Result<bool>>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ISha256HashingService _sha256HashingService;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserRepository _userRepository;

        public LogoutHanlder(
            IRefreshTokenRepository refreshTokenRepository,
            ISha256HashingService sha256HashingService,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository,
            IUserRepository userRepository
            ) 
        { 
            _refreshTokenRepository = refreshTokenRepository;
            _sha256HashingService = sha256HashingService;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<bool>> Handle(LogoutCommand request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            if (userId == Guid.Empty)
            {
                return Result<bool>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return Result<bool>.Failure("Refresh token is required.", ErrorCodes.InvalidToken);
            }

            var tokenHash = _sha256HashingService.ComputeHash(request.RefreshToken);
            var refreshTokenEntity = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, ct);

            if (refreshTokenEntity == null || refreshTokenEntity.RevokedAt != null)
            {
                return Result<bool>.Failure("Token is invalid or already revoked.", ErrorCodes.InvalidToken);
            }

            refreshTokenEntity.RevokedAt = DateTimeOffset.UtcNow;
            var RevokedToken = await _refreshTokenRepository.UpdateAsync(refreshTokenEntity, ct);

            if (RevokedToken == null)
            {
                return Result<bool>.Failure("Failed to revoke token.", ErrorCodes.InternalError);
            }

            var user = await _userRepository.GetByIdAsync(userId, ct);

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                Email = user.Email,
                RefresTokenId = refreshTokenEntity.Id,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Action = AuditLogActions.UserLoggedOut,
                EntityId = refreshTokenEntity.Id,
                Values = auditLogValues,
                Description = $"User {user.Email} logged out and revoked refresh token.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<bool>.Success(true);
        }
    }
}
