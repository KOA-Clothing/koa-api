using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Users.Commands.UpdatePassword
{
    public class UpdatePasswordHandler : IRequestHandler<UpdatePasswordCommand, Result<UpdatePasswordResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IClerkSyncService _clerkSyncService;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;

        public UpdatePasswordHandler(
            IUserRepository userRepository,
            IClerkSyncService clerkSyncService,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _userRepository = userRepository;
            _clerkSyncService = clerkSyncService;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<UpdatePasswordResponse>> Handle(UpdatePasswordCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<UpdatePasswordResponse>.Failure("User not authenticated", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);
            if (user == null)
            {
                return Result<UpdatePasswordResponse>.Failure("User not found", ErrorCodes.UserNotFound);
            }

            await _clerkSyncService.UpdatePasswordAsync(clerkUserId, request.Password, ct);

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                UserId = user.Id,
                ClerkUserId = clerkUserId,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Action = AuditLogActions.UserPasswordUpdated,
                EntityId = user.Id,
                Values = auditLogValues,
                Description = $"User {user.Email} updated the password.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<UpdatePasswordResponse>.Success(new UpdatePasswordResponse
            {
                ClerkUserId = clerkUserId,
                UserId = user.Id,
                UpdatedAt = DateTimeOffset.UtcNow
            });

        }
    }
}
