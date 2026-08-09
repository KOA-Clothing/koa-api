using Application.Users.Commands.ChangeDefaultAddress;
using Application.Users.Commands.CreateAddress;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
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

        public DeleteAddressHandler(
            IUserContext userContext,
            IAddressRepository addressRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _addressRepository = addressRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<DeleteAddressResponse>> Handle(DeleteAddressCommand request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            if (userId == Guid.Empty)
            {
                return Result<DeleteAddressResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var deleted = await _addressRepository.DeleteAsync(request.AddressId, ct);

            if (deleted == null || deleted.DeletedAt == null)
            {
                return Result<DeleteAddressResponse>.Failure("Failed to delete.", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();
            var userEmail = _userContext.GetUserEmail();

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Action = AuditLogActions.DefaultAddressChanged,
                EntityId = deleted.Id,
                Description = $"User {userEmail} deleted the address {deleted.Id}.",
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
