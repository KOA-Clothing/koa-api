using Application.Users.Commands.UpdateUser;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Application.Users.Commands.DeleteUser
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result<DeleteUserResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserContext _userContext;

        //private readonly IOrderRepository _orderRepository;

        public DeleteUserCommandHandler(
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

        public async Task<Result<DeleteUserResponse>> Handle(DeleteUserCommand request, CancellationToken ct)
        {
            // Get original record
            var user = await _userRepository.GetByClerkUserIdAsync(request.ClerkId, ct);
            if (user == null)
            {
                return Result<DeleteUserResponse>.Failure("User not found", ErrorCodes.UserNotFound);
            }

            // check if the user has ongoing order.
            // if so, do not let the account to be deldeted.
            var deleted = await _userRepository.DeleteAsync(user, ct);
            if (deleted == null)
            {
                return Result<DeleteUserResponse>.Failure("Failed to delete the user", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                UserId = deleted.Id,
                ClerkId = deleted.ClerkId
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = deleted.Id,
                Action = AuditLogActions.UserDeleted,
                EntityId = deleted.Id,
                Values = auditLogValues,
                Description = $"User {deleted.Email} deleted",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            // return result
            return Result<DeleteUserResponse>.Success(new DeleteUserResponse
            {
                ClerkId = deleted.ClerkId,
                UserId = deleted.Id,
                DeletedAt = deleted.DeletedAt
            });
        }
    }
}
 