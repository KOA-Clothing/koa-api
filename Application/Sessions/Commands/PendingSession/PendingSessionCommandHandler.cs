using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Sessions.Commands.PendingSession
{
    public class PendingSessionCommandHandler : IRequestHandler<PendingSessionCommand, Result<PendingSessionResponse>>
    {
        private readonly IUserSessionRepository _userSessionRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserRepository _userRepository;

        public PendingSessionCommandHandler(
            IUserSessionRepository userSessionRepository,
            IAuditLogRepository auditLogRepository,
            IUserRepository userRepository
            )
        {
            _userSessionRepository = userSessionRepository;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<PendingSessionResponse>> Handle(PendingSessionCommand request, CancellationToken ct)
        {
            var user = await _userRepository.GetByClerkUserIdAsync(request.ClerkUserId, ct);
            if (user == null)
            {
                return Result<PendingSessionResponse>.Failure("User not found", ErrorCodes.UserNotFound);
            }

            var session = await _userSessionRepository.GetByClerkSessionId(request.ClerkSessionId, ct);

            if (session == null)
            {
                return Result<PendingSessionResponse>.Failure("Session not found", ErrorCodes.SessionNotFound);
            }

            session.UpdatedAt = DateTimeOffset.UtcNow;
            session.Status = request.Status;

            var updated = await _userSessionRepository.UpdateAsync(session, ct);

            if (updated == null)
            {
                return Result<PendingSessionResponse>.Failure("Session not updated", ErrorCodes.OperationFailed);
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
                Action = AuditLogActions.SessionPending,
                EntityId = session.Id,
                Values = auditLogValues,
                Description = $"Session {session.Id} marked as pending for {user.Email}.",
                IpAddress = session.IpAddress,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<PendingSessionResponse>.Success(new PendingSessionResponse
            {
                ClerkSessionId = updated.ClerkSessionId,
                ClerkUserId = updated.ClerkUserId,
                ClerkClientId = updated.ClerkClientId,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
