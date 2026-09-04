using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Users.Events.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UpdateUserResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserContext _userContext;

        public UpdateUserCommandHandler(
            IUserRepository userRepository,
            IAuditLogRepository auditLogRepository,
            IRoleRepository roleRepository,
            IUserContext userContext
            )
        {
            _userRepository = userRepository;
            _auditLogRepository = auditLogRepository;
            _roleRepository = roleRepository;
            _userContext = userContext;
        }

        public async Task<Result<UpdateUserResponse>> Handle(UpdateUserCommand request, CancellationToken ct)
        {
            // Get original record
            var user = await _userRepository.GetByClerkUserIdAsync(request.ClerkId, ct);
            if(user == null)
            {
                return Result<UpdateUserResponse>.Failure("User not found", ErrorCodes.UserNotFound);
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.PasswordEnabled = request.PasswordEnabled;

            // update user record
            var updated = await _userRepository.UpdateAsync(user, ct);
            if (updated == null)
            {
                return Result<UpdateUserResponse>.Failure("Failed to update user", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                UserId = updated.Id,
                FirstName = updated.FirstName,
                LastName = updated.LastName,
                email = updated.Email,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = updated.Id,
                Action = AuditLogActions.UserUpdated,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"User information of {updated.Id} updated",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            // return result
            return Result<UpdateUserResponse>.Success(new UpdateUserResponse
            {
                ClerkId = updated.ClerkId,
                UserId = updated.Id,
                Email = updated.Email,
                FirstName = updated.FirstName,
                LastName = updated.LastName,
                PasswordEnabled = updated.PasswordEnabled.ToString(),
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
