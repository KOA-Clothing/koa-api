using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System.Text.Json;

namespace Application.Authentication.Commands.VerifyEmail
{
    public class VerifyEmailHanlder : IRequestHandler<VerifyEmailCommand, Result<VerifyEmailResponse>>
    {
        private readonly ISha256HashingService _hashingService;
        private readonly IEmailVerificationRepository _emailVerificationRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserRepository _userRepository;

        public VerifyEmailHanlder(
            ISha256HashingService hashingService,
            IEmailVerificationRepository emailVerificationRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository,
            IUserRepository userRepository
            )
        {
            _hashingService = hashingService;
            _emailVerificationRepository = emailVerificationRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<VerifyEmailResponse>> Handle(VerifyEmailCommand request, CancellationToken ct)
        {
            var incomingTokenHash = _hashingService.ComputeHash(request.Token);

            var tokenRecord = await _emailVerificationRepository.GetByTokenAsync(incomingTokenHash, ct);

            if(tokenRecord == null)
            {
                return Result<VerifyEmailResponse>.Failure("Invalid token", ErrorCodes.InvalidToken);
            }

            if (tokenRecord.VerifiedAt != null)
            {
                return Result<VerifyEmailResponse>.Failure("Token already verified", ErrorCodes.TokenAlreadyVerified);
            }

            if (tokenRecord.ExpiresAt < DateTimeOffset.UtcNow)
            {
                return Result<VerifyEmailResponse>.Failure("Token expired", ErrorCodes.TokenExpired);
            }

            var isTokenMatch = _hashingService.VerifyHash(request.Token, tokenRecord.TokenHash);

            if (!isTokenMatch)
            {
                return Result<VerifyEmailResponse>.Failure("Invalid token", ErrorCodes.InvalidToken);
            }

            // update token record as used
            tokenRecord.VerifiedAt = DateTimeOffset.UtcNow;

            var updatedTokenRecord = await _emailVerificationRepository.UpdateAsync(tokenRecord, ct);

            if(updatedTokenRecord == null)
            {
                return Result<VerifyEmailResponse>.Failure("Failed to update token record", ErrorCodes.InternalError);
            }

            // update user as verified
            var user = await _userRepository.GetByIdAsync(updatedTokenRecord.UserId, ct);
            user.IsVerified = true;
            user.UpdatedAt = DateTimeOffset.UtcNow;
            var updatedUser = await _userRepository.UpdateAsync(user, ct);

            if(updatedUser == null)
            {
                return Result<VerifyEmailResponse>.Failure("Failed to verify user", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                Email = updatedTokenRecord.User.Email,
                VerifiedAt = updatedTokenRecord.VerifiedAt,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = updatedTokenRecord.User.Id,
                Action = AuditLogActions.EmailVerified,
                EntityId = updatedTokenRecord.Id,
                Values = auditLogValues,
                Description = $"Email {updatedTokenRecord.User.Email} verified.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<VerifyEmailResponse>.Success(new VerifyEmailResponse({
                Email = updatedTokenRecord.User.Email,
                IsVerified = updatedUser.IsVerified,
                VerifiedAt = updatedTokenRecord.VerifiedAt
            }));
        }
    }
}
