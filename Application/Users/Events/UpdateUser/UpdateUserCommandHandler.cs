using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models.ClerkEvents.Users;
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
            user.ProfileImageUrl = request.ProfileImageUrl;
            user.PasswordEnabled = request.PasswordEnabled;
            user.UpdatedAt = DateTimeOffset.UtcNow;

            var incomingAccounts = request.ExternalAccounts.Select(ea => new ExternalAccountDto
            {
                Provider = ea.Provider,
                ProviderUserId = ea.ProviderUserId,
                EmailAddress = ea.EmailAddress
            }).ToList();

            // 2. Remove orphaned external accounts (unlinked by user in Clerk)
            var accountsToRemove = user.ExternalAccounts
                .Where(existing => !incomingAccounts.Any(inc =>
                    inc.Provider == existing.Provider &&
                    inc.ProviderUserId == existing.ProviderUserId))
                .ToList();

            foreach (var account in accountsToRemove)
            {
                user.ExternalAccounts.Remove(account);
            }

            // 3. Add new external accounts (newly linked by user in Clerk)
            foreach (var incoming in incomingAccounts)
            {
                var exists = user.ExternalAccounts.Any(existing =>
                    existing.Provider == incoming.Provider &&
                    existing.ProviderUserId == incoming.ProviderUserId);

                if (!exists)
                {
                    user.ExternalAccounts.Add(new UserExternalAccount
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Provider = incoming.Provider,
                        ProviderUserId = incoming.ProviderUserId,
                        EmailAddress = incoming.EmailAddress,
                        CreatedAt = DateTimeOffset.UtcNow,
                    });
                }
            }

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
                ActiveProviders = updated.ExternalAccounts.Select(e => e.Provider.ToString())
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
