using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System.Net;
using System.Text.Json;

namespace Application.Address.Commands.Update
{
    public class UpdateAddressHandler : IRequestHandler<UpdateAddressCommand, Result<UpdateAddressResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IAddressRepository _addressRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserRepository _userRepository;

        public UpdateAddressHandler(
            IUserContext userContext,
            IAddressRepository addressRepository,
            IAuditLogRepository auditLogRepository,
            IUserRepository userRepository
            )
        {
            _addressRepository = addressRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<UpdateAddressResponse>> Handle(UpdateAddressCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();

            if (clerkUserId == string.Empty)
            {
                return Result<UpdateAddressResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);

            if (user == null)
            {
                return Result<UpdateAddressResponse>.Failure("User not found.", ErrorCodes.UserNotFound);
            }

            var current = await _addressRepository.GetByIdAsync(request.AddressId, ct);

            if (current == null)
            {
                return Result<UpdateAddressResponse>.Failure("Address not found.", ErrorCodes.NotFound);
            }

            if (current.UserId != user.Id)
            {
                return Result<UpdateAddressResponse>.Failure("Address does not belong to the current user.", ErrorCodes.Unauthorized);
            }

            current.Label = request.Label;
            current.HouseNo = request.HouseNo;
            current.AddressLine1 = request.AddressLine1;
            current.AddressLine2 = request.AddressLine2;
            current.City = request.City;
            current.Province = request.Province;
            current.Zipcode = request.Zipcode;
            current.Type = request.Type;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _addressRepository.UpdateAsync(current, ct);

            if(updated == null)
            {
                return Result<UpdateAddressResponse>.Failure("Failed to update address.", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                UserId = user.Id,
                AddressId = updated.Id,
                Label = updated.Label,
                HouseNo = updated.HouseNo,
                AddressLine1 = updated.AddressLine1,
                AddressLine2 = updated.AddressLine2,
                City = updated.City,
                Province = updated.Province,
                Zipcode = updated.Zipcode,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = updated.UserId,
                Action = AuditLogActions.AddressUpdated,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"User {user.Email} updated the address {updated.Id}.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<UpdateAddressResponse>.Success(new UpdateAddressResponse
            {
                Id = updated.Id,
                Label = updated.Label,
                HouseNo = updated.HouseNo,
                AddressLine1 = updated.AddressLine1,
                AddressLine2 = updated.AddressLine2,
                City = updated.City,
                Province = updated.Province,
                Zipcode = updated.Zipcode,
                Type = updated.Type,
                UpdatedAt = updated.UpdatedAt,
            });
        }
    }
}
