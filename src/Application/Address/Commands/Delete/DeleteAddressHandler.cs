using Application.Users.Commands.ChangeDefaultAddress;
using Application.Users.Commands.CreateAddress;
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

namespace Application.Address.Commands.Delete
{
    public class DeleteAddressHandler : IRequestHandler<DeleteAddressCommand, Result<DeleteAddressResponse>>
    {
        private readonly IAddressRepository _addressRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserRepository _userRepository;

        public DeleteAddressHandler(
            IUserContext userContext,
            IAddressRepository addressRepository,
            IAuditLogRepository auditLogRepository,
            IUserRepository userRepository
            )
        {
            _userContext = userContext;
            _addressRepository = addressRepository;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<DeleteAddressResponse>> Handle(DeleteAddressCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();

            if (clerkUserId == string.Empty)
            {
                return Result<DeleteAddressResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);

            if (user == null)
            {
                return Result<DeleteAddressResponse>.Failure("User not found.", ErrorCodes.UserNotFound);
            }

            var address = await _addressRepository.GetByIdAsync(request.AddressId, ct);

            if (address == null)
            {
                return Result<DeleteAddressResponse>.Failure("Address not found.", ErrorCodes.NotFound);
            }

            if (address.UserId != user.Id)
            {
                return Result<DeleteAddressResponse>.Failure("Address does not belong to the current user.", ErrorCodes.Unauthorized);
            }

            var deleted = await _addressRepository.DeleteAsync(request.AddressId, ct);

            if (deleted == null || deleted.DeletedAt == null)
            {
                return Result<DeleteAddressResponse>.Failure("Failed to delete.", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Action = AuditLogActions.AddressDeleted,
                EntityId = deleted.Id,
                Description = $"User {user.Email} deleted the address {deleted.Id}.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            // after implementing the orders table, set the last used orderID as the primary for this user if he deletes
            return Result<DeleteAddressResponse>.Success(new DeleteAddressResponse
            {
                AddressId = deleted.Id,
                DeletedAt = deleted.DeletedAt,
            });
        }
    }
}
