using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Sessions.Commands.RemoveSession
{
    public class RemoveSessionCommandHandler : IRequestHandler<RemoveSessionCommand, Result<RemoveSessionResponse>>
    {
        private readonly IUserSessionRepository _userSessionRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserRepository _userRepository;

        public RemoveSessionCommandHandler(
            IUserSessionRepository userSessionRepository,
            IAuditLogRepository auditLogRepository,
            IUserRepository userRepository
            )
        {
            _userSessionRepository = userSessionRepository;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<RemoveSessionResponse>> Handle(RemoveSessionCommand request, CancellationToken ct)
        {
            var user = await _userRepository.GetByClerkUserIdAsync(request.ClerkUserId, ct);
            if (user == null)
            {
                return Result<RemoveSessionResponse>.Failure("User not found", ErrorCodes.UserNotFound);
            }

            var session = await _userSessionRepository.GetByClerkSessionId(request.ClerkSessionId, ct);

            if (session == null)
            {
                return Result<RemoveSessionResponse>.Failure("Session not found", ErrorCodes.SessionNotFound);
            }

            var removed = await _userSessionRepository.DeleteAsync(session, ct);

            if (removed == null)
            {
                return Result<RemoveSessionResponse>.Failure("Session not removed", ErrorCodes.OperationFailed);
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
                Action = AuditLogActions.SessionRemoved,
                EntityId = session.Id,
                Values = auditLogValues,
                Description = $"Session {session.Id} removed for {user.Email}.",
                IpAddress = session.IpAddress,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<RemoveSessionResponse>.Success(new RemoveSessionResponse
            {
                ClerkSessionId = session.ClerkSessionId,
                ClerkUserId = session.ClerkUserId,
                ClerkClientId = session.ClerkClientId,
                RemovedAt = DateTimeOffset.UtcNow
            });
        }
    }
}
