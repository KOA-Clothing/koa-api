using Application.Users.Commands.ChangeDefaultAddress;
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

namespace Application.PhoneNumber.Commands.ChangeDefault
{
    public class ChangeDefaultPhoneNumberHandler : IRequestHandler<ChangeDefaultPhoneNumberCommand, Result<ChangeDefaultPhoneNumberResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IPhoneNumberRepository _phoneNumberRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        public ChangeDefaultPhoneNumberHandler(
            IUserContext userContext,
            IPhoneNumberRepository phoneNumberRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _phoneNumberRepository = phoneNumberRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ChangeDefaultPhoneNumberResponse>> Handle(ChangeDefaultPhoneNumberCommand request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            if (userId == Guid.Empty)
            {
                return Result<ChangeDefaultPhoneNumberResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var previousDefault = await _phoneNumberRepository.GetDefaultAsync(userId, ct);

            var newDefault = await _phoneNumberRepository.ChangeDefaultAsync(userId, request.NewDefaultPhoneNumberId, ct);

            if (newDefault == null)
            {
                return Result<ChangeDefaultPhoneNumberResponse>.Failure("Default address changing failed", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();
            var userEmail = _userContext.GetUserEmail();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                UserId = userId,
                previousDefaultPhoneNumberId = previousDefault.Id,
                NewDefaultPhoneNumberId = newDefault.Id,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Action = AuditLogActions.DefaultPhoneNumberChanged,
                EntityId = newDefault.Id,
                Values = auditLogValues,
                Description = $"User {userEmail} changed the default phone number.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ChangeDefaultPhoneNumberResponse>.Success(new ChangeDefaultPhoneNumberResponse
            {
                PhoneNumberId = newDefault.UserId,
                IsDefault = newDefault.IsDefault,
                UpdatedAt = newDefault.UpdatedAt,
            });
        }
    }
}
