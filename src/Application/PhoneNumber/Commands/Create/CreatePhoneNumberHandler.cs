using Application.PhoneNumber.Queries.GetAll;
using Application.Users.Commands.CreateAddress;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.PhoneNumber.Commands.Create
{
    public class CreatePhoneNumberHandler : IRequestHandler<CreatePhoneNumberCommand, Result<CreatePhoneNumberResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IPhoneNumberRepository _phoneNumberRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserRepository _userRepository;

        public CreatePhoneNumberHandler(
            IUserContext userContext,
            IPhoneNumberRepository phoneNumberRepository,
            IAuditLogRepository auditLogRepository,
            IUserRepository userRepository
            )
        {
            _userContext = userContext;
            _phoneNumberRepository = phoneNumberRepository;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<CreatePhoneNumberResponse>> Handle(CreatePhoneNumberCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();

            if (clerkUserId == string.Empty)
            {
                return Result<CreatePhoneNumberResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);

            if (user == null)
            {
                return Result<CreatePhoneNumberResponse>.Failure("User not found.", ErrorCodes.UserNotFound);
            }

            var phoneNumberCount = await _phoneNumberRepository.GetCountAsync(user.Id, ct);

            var isDefault = false;

            if (phoneNumberCount == 0)
            {
                isDefault = true;
            }

            // Creare the phone number
            var phoneNumber = await _phoneNumberRepository.AddAsync(new Domain.Entities.PhoneNumber
            {
                Id = Guid.NewGuid(),
                Label = request.Label,
                UserId = user.Id,
                PhoneNo = request.PhoneNumber,
                CountryCode = "+94",
                Type = request.Type,
                IsVerified = false,
                IsActive = true,
                IsDefault = isDefault,
                CreatedAt = DateTimeOffset.UtcNow,
            });

            if (phoneNumber == null)
            {
                return Result<CreatePhoneNumberResponse>.Failure("Failed to add adress", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();

            // Create an audit log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                UserId = user.Id,
                Label = phoneNumber.Label,
                PhoneNumber = phoneNumber.PhoneNo,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Action = AuditLogActions.NewPhoneNumberCreated,
                EntityId = phoneNumber.Id,
                Values = auditLogValues,
                Description = $"User {user.Email} added a new phone number {phoneNumber.Id}.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<CreatePhoneNumberResponse>.Success(new CreatePhoneNumberResponse
            {
                Id = phoneNumber.Id,
                Label = phoneNumber.Label,
                PhoneNumber = phoneNumber.PhoneNo,
                CountryCode = phoneNumber.CountryCode ?? "+94",
                Type = phoneNumber.Type,
                IsActive = phoneNumber.IsActive,
                IsVerified = phoneNumber.IsVerified,
                IsDefault = phoneNumber.IsDefault,
                CreatedAt = phoneNumber.CreatedAt,
                UpdatedAt = phoneNumber.UpdatedAt
            });
        }
    }
}
