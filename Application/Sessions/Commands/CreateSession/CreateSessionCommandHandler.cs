using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Sessions.Commands.CreateSession
{
    public class CreateSessionCommandHandler : IRequestHandler<CreateSessionCommand, Result<CreateSessionResponse>>
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserSessionRepository _userSessionRepository;
        private readonly IUserRepository _userRepository;

        public CreateSessionCommandHandler(
            IAuditLogRepository auditLogRepository,
            IUserSessionRepository userSessionRepository,
            IUserRepository userRepository
            )
        {
            _auditLogRepository = auditLogRepository;
            _userSessionRepository = userSessionRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<CreateSessionResponse>> Handle(CreateSessionCommand request, CancellationToken ct)
        {
            // get user by clerk user Id
            var user = await _userRepository.GetByClerkUserIdAsync(request.ClerkUserId, ct);
            if (user == null)
            {
                return Result<CreateSessionResponse>.Failure("User not found", ErrorCodes.UserNotFound);
            }

            var session = await _userSessionRepository.AddAdsync(new Domain.Entities.UserSession
            {
                Id = Guid.Empty,
                ClerkUserId = request.ClerkUserId,
                ClerkSessionId = request.ClerkSessionId,
                ClerkClientId = request.ClerkClientId,
                UserId = user.Id,
                BrowserName = request.BrowserName,
                BrowserVersion = request.BrowserVersion,
                DeviceType = request.DeviceType,
                IsMobile = request.IsMobile,
                City = request.City,
                Country = request.Country,
                IpAddress = request.IpAddress,
                Status = request.Status,
                CreatedAt = request.CreatedAt,
                ExpiresAt = request.ExpiresAt
            }, ct);

            if(session == null)
            {
                return Result<CreateSessionResponse>.Failure("Failed to create session", ErrorCodes.OperationFailed);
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
                Action = AuditLogActions.SessionCreated,
                EntityId = session.Id,
                Values = auditLogValues,
                Description = $"New session {session.Id} created by {user.Email}.",
                IpAddress = session.IpAddress,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            // return result
            return Result<CreateSessionResponse>.Success(new CreateSessionResponse
            {
                Id = session.Id,
                ClerkUserId = session.ClerkUserId,
                ClerkSessionId = session.ClerkSessionId,
                ClerkClientId = session.ClerkClientId,
                UserId = session.UserId,
                BrowserName = session.BrowserName,
                BrowserVersion = session.BrowserVersion,
                DeviceType = session.DeviceType,
                IsMobile = session.IsMobile,
                City = session.City,
                Country = session.Country,
                IpAddress = session.IpAddress,
                Status = session.Status,
                CreatedAt = session.CreatedAt,
                ExpiresAt = session.ExpiresAt
            });
        }
    }
}
