using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System.Text.Json;

namespace Application.Address.Commands.Update
{
    public class UpdateAddressHandler : IRequestHandler<UpdateAddressCommand, Result<UpdateAddressResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IAddressRepository _addressRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public UpdateAddressHandler(
            IUserContext userContext,
            IAddressRepository addressRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _addressRepository = addressRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<UpdateAddressResponse>> Handle(UpdateAddressCommand request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();
            var userEmail = _userContext.GetUserEmail();

            if(userId == Guid.Empty)
            {
                return Result<UpdateAddressResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var current = await _addressRepository.GetByIdAsync(request.AddressId, ct);

            if (current == null)
            {
                return Result<UpdateAddressResponse>.Failure("Address not found.", ErrorCodes.NotFound);
            }

            current.HouseNo = request.HouseNo;
            current.AddressLine1 = request.AddressLine1;
            current.AddressLine2 = request.AddressLine2;
            current.City = request.City;
            current.Province = request.Province;
            current.Zipcode = request.Zipcode;
            current.Type = request.Type;

            var updated = await _addressRepository.UpdateAsync(current, ct);

            if(updated == null)
            {
                return Result<UpdateAddressResponse>.Failure("Failed to update address.", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                HouseNo = updated.HouseNo,
                AddressLine1 = updated.AddressLine1,
                AddressLine2 = updated.AddressLine2,
                City = updated.City,
                Province = updated.Province,
                Zipcode = updated.Zipcode,
                UpdatedAt = updated.UpdatedAt,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Action = AuditLogActions.AddressUpdated,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"User {userId} updated the address {updated.Id}.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<UpdateAddressResponse>.Success(new UpdateAddressResponse
            {
                Id = updated.Id,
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
