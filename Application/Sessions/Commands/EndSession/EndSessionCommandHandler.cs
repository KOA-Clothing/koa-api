using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Sessions.Commands.EndSession
{
    public class EndSessionCommandHandler : IRequestHandler<EndSessionCommand, Result<EndSessionResponse>>
    {
        private readonly IUserSessionRepository _userSessionRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserRepository _userRepository;

        public EndSessionCommandHandler(
            IUserSessionRepository userSessionRepository,
            IAuditLogRepository auditLogRepository,
            IUserRepository userRepository
            )
        {
            _userSessionRepository = userSessionRepository;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<EndSessionResponse>> Handle(EndSessionCommand request, CancellationToken ct)
        {
            var user = await _userRepository.GetByClerkUserIdAsync(request.ClerkUserId, ct);
            if(user == null)
            {
                return Result<EndSessionResponse>.Failure("User not found", ErrorCodes.UserNotFound);
            }

            var session = await _userSessionRepository.GetByClerkSessionId(request.ClerkSessionId, ct);

            if (session == null)
            {
                return Result<EndSessionResponse>.Failure("Session not found", ErrorCodes.SessionNotFound);
            }

            session.UpdatedAt = DateTimeOffset.UtcNow;
            session.Status = request.Status;

            var updated = await _userSessionRepository.UpdateAdsync(session, ct);

            if (updated == null)
            {
                return Result<EndSessionResponse>.Failure("Session not updated", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                UserId = user.Id,
                ClerkUserId = session.ClerkUserId,
                ClerkSessionId = session.ClerkSessionId,
                ClerkClientId = session.ClerkClientId,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = user.Id,
                Action = AuditLogActions.SessionEnded,
                EntityId = session.Id,
                Values = auditLogValues,
                Description = $"New session {session.Id} created by {user.Email}.",
                IpAddress = session.IpAddress,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<EndSessionResponse>.Success(new EndSessionResponse
            {
                ClerkSessionId = updated.ClerkSessionId,
                ClerkUserId = updated.ClerkUserId,
                ClerkClientId = updated.ClerkClientId,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
