using Application.Address.Commands.Update;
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

        public UpdatePhoneNumberHandler(
            IPhoneNumberRepository phoneNumberRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _phoneNumberRepository = phoneNumberRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<UpdatePhoneNumberResponse>> Handle(UpdatePhoneNumberCommand request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            if (userId == Guid.Empty)
            {
                return Result<UpdatePhoneNumberResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var current = await _phoneNumberRepository.GetByIdAsync(request.PhoneNumberId, ct);

            if (current == null)
            {
                return Result<UpdatePhoneNumberResponse>.Failure("Address not found.", ErrorCodes.NotFound);
            }

            current.PhoneNo = request.PhoneNumber;
            current.Type = request.Type;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _phoneNumberRepository.UpdateAsync(current, ct);

            if (updated == null)
            {
                return Result<UpdatePhoneNumberResponse>.Failure("Failed to update address.", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();
            var userEmail = _userContext.GetUserEmail();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                PhoneNumber = updated.PhoneNo,
                Type = updated.Type,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Action = AuditLogActions.PhoneNumberUpdated,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"User {userId} updated the phone number {updated.Id}.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<UpdatePhoneNumberResponse>.Success(new UpdatePhoneNumberResponse
            {
                Id = updated.Id,
                PhoneNumber = updated.PhoneNo,
                CountryCode = updated.CountryCode,
                Type = updated.Type,
                IsActive = updated.IsActive,
                IsDefault = updated.IsDefault,
                IsVerified = updated.IsVerified,
                UpdatedAt = updated.UpdatedAt,
            });
        }
    }
}
