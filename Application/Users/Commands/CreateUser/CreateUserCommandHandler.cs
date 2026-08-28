using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<CreateUserResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserContext _userContext;

        public CreateUserCommandHandler(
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
                RoleId = defaultRole.Id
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
                RoleId = newUser.RoleId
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

            return Result<CreateUserResponse>.Success(new CreateUserResponse
            {
                ClerkId = newUser.ClerkId,
                Email = newUser.Email,
                RoleId = defaultRole.Id,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                RoleName = defaultRole.Name
            });
            
        }
    }
}
