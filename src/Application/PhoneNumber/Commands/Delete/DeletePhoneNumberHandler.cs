using Application.Address.Commands.Delete;
using Application.PhoneNumber.Commands.Create;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Commands.Delete
{
    public class DeletePhoneNumberHandler : IRequestHandler<DeletePhoneNumberCommand, Result<DeletePhoneNumberResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IPhoneNumberRepository _phonenumberRepository;
        private readonly IUserRepository _userRepository;

        public DeletePhoneNumberHandler(
            IPhoneNumberRepository phonenumberRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository,
            IUserRepository userRepository
            )
        {
            _phonenumberRepository = phonenumberRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<DeletePhoneNumberResponse>> Handle(DeletePhoneNumberCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();

            if (clerkUserId == string.Empty)
            {
                return Result<DeletePhoneNumberResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);

            if (user == null)
            {
                return Result<DeletePhoneNumberResponse>.Failure("User not found.", ErrorCodes.UserNotFound);
            }

            var phoneNumber = await _phonenumberRepository.GetByIdAsync(request.PhoneNumberId, ct);

            if (phoneNumber == null)
            {
                return Result<DeletePhoneNumberResponse>.Failure("Phone number not found.", ErrorCodes.NotFound);
            }

            if (phoneNumber.UserId != user.Id)
            {
                return Result<DeletePhoneNumberResponse>.Failure("Phone number does not belong to the current user.", ErrorCodes.Unauthorized);
            }

            var deleted = await _phonenumberRepository.DeleteAsync(request.PhoneNumberId, ct);

            if (deleted == null || deleted.DeletedAt == null)
            {
                return Result<DeletePhoneNumberResponse>.Failure("Failed to delete.", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();

            // Add audit log
            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Action = AuditLogActions.PhoneNumberDeleted,
                EntityId = deleted.Id,
                Description = $"User {user.Email} deleted the phone number {deleted.Id}.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            // after implementing the orders table, set the last used orderID as the primary for this user if he deletes
            return Result<DeletePhoneNumberResponse>.Success(new DeletePhoneNumberResponse
            {
                PhoneNumberId = deleted.Id,
                DeletedAt = deleted.DeletedAt,
            });
        }
    }
}
