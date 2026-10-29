using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System.Text.Json;

namespace Application.Users.Events.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<CreateUserResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserContext _userContext;
        private readonly IClerkSyncService _clerkSyncService;

        public CreateUserCommandHandler(
            IUserRepository userRepository,
            IAuditLogRepository auditLogRepository,
            IRoleRepository roleRepository,
            IUserContext userContext,
            IClerkSyncService clerkSyncService
            )
        {
            _userRepository = userRepository;
            _auditLogRepository = auditLogRepository;
            _roleRepository = roleRepository;
            _userContext = userContext;
            _clerkSyncService = clerkSyncService;
        }

        public async Task<Result<CreateUserResponse>> Handle(CreateUserCommand request, CancellationToken ct)
        {
            // get the default role
            var defaultRole = await _roleRepository.GetDefaultAsync(ct);
            if(defaultRole == null)
            {
                return Result<CreateUserResponse>.Failure("Default role not set", ErrorCodes.DefaultRoleNotSet);
            }

            //create user record
            var user = new User
            {
                ClerkId = request.ClerkId,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                ProfileImageUrl = request.ProfileImageUrl,
                RoleId = defaultRole.Id,
                PasswordEnabled = request.PasswordEnabled,
                ExternalAccounts = request.ExternalAccounts.Select(ea => new UserExternalAccount
                {
                    Id = Guid.NewGuid(),
                    Provider = ea.Provider,
                    ProviderUserId = ea.ProviderUserId,
                    EmailAddress = ea.EmailAddress,
                    CreatedAt = DateTimeOffset.UtcNow,
                }).ToList()
            };
            var newUser = await _userRepository.AddAsync(user, ct);

            if(newUser == null)
            {
                return Result<CreateUserResponse>.Failure("Failed to create user", ErrorCodes.RegistrationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                UserId = newUser.Id,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                RoleId = newUser.RoleId,
                ExternalProviders = newUser.ExternalAccounts.Select(e => e.Provider.ToString())
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = newUser.Id,
                Action = AuditLogActions.UserRegistered,
                EntityId = newUser.Id,
                Values = auditLogValues,
                Description = $"New user {newUser.Email} registered",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            // Sync the role to Clerk's public metadata
            await _clerkSyncService.SetUserMetadataAsync(newUser.ClerkId, defaultRole.Name, false, ct);

            return Result<CreateUserResponse>.Success(new CreateUserResponse
            {
                ClerkId = newUser.ClerkId,
                Email = newUser.Email,
                RoleId = defaultRole.Id,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                RoleName = defaultRole.Name,
                PasswordEnabled = newUser.PasswordEnabled,
            });
            
        }
    }
}
