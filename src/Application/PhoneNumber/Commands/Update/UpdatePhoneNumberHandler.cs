using Application.Address.Commands.Update;
using Application.PhoneNumber.Commands.Delete;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.PhoneNumber.Commands.Update
{
    public class UpdatePhoneNumberHandler : IRequestHandler<UpdatePhoneNumberCommand, Result<UpdatePhoneNumberResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IPhoneNumberRepository _phoneNumberRepository;
        private readonly IUserRepository _userRepository;

        public UpdatePhoneNumberHandler(
            IPhoneNumberRepository phoneNumberRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository,
            IUserRepository userRepository
            )
        {
            _phoneNumberRepository = phoneNumberRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<UpdatePhoneNumberResponse>> Handle(UpdatePhoneNumberCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();

            if (clerkUserId == string.Empty)
            {
                return Result<UpdatePhoneNumberResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);

            if (user == null)
            {
                return Result<UpdatePhoneNumberResponse>.Failure("User not found.", ErrorCodes.UserNotFound);
            }

            var current = await _phoneNumberRepository.GetByIdAsync(request.PhoneNumberId, ct);

            if (current == null)
            {
                return Result<UpdatePhoneNumberResponse>.Failure("Phone number not found.", ErrorCodes.NotFound);
            }

            if (current.UserId != user.Id)
            {
                return Result<UpdatePhoneNumberResponse>.Failure("Phone number does not belong to the current user.", ErrorCodes.Unauthorized);
            }

            current.Label = request.Label;
            current.PhoneNo = request.PhoneNumber;
            current.Type = request.Type;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _phoneNumberRepository.UpdateAsync(current, ct);

            if (updated == null)
            {
                return Result<UpdatePhoneNumberResponse>.Failure("Failed to update address.", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                Label = request.Label,
                PhoneNumber = updated.PhoneNo,
                Type = updated.Type,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Action = AuditLogActions.PhoneNumberUpdated,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"User {user.Email} updated the phone number {updated.Id}.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<UpdatePhoneNumberResponse>.Success(new UpdatePhoneNumberResponse
            {
                Id = updated.Id,
                Label = updated.Label,
                PhoneNumber = updated.PhoneNo,
                CountryCode = updated.CountryCode ?? "+94",
                Type = updated.Type,
                IsActive = updated.IsActive,
                IsDefault = updated.IsDefault,
                IsVerified = updated.IsVerified,
                UpdatedAt = updated.UpdatedAt,
            });
        }
    }
}
