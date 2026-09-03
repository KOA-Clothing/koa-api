using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System.Text.Json;

namespace Application.Users.Commands.CreateAddress
{
    public class CreateAddressHandler : IRequestHandler<CreateAddressCommand, Result<CreateAddressResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IAddressRepository _addressRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserRepository _userRepository;


        public CreateAddressHandler(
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

        public async Task<Result<CreateAddressResponse>> Handle(CreateAddressCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();

            if (clerkUserId == string.Empty)
            {
                return Result<CreateAddressResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);

            if (user == null)
            {
                return Result<CreateAddressResponse>.Failure("User not found.", ErrorCodes.UserNotFound);
            }

            var addressCount = await _addressRepository.GetCountAsync(user.Id, ct);

            var isDefault = false;

            if (addressCount == 0)
            {
                isDefault = true;
            }

            var address = await _addressRepository.AddAsync(new Domain.Entities.Address
            {
                Id = Guid.NewGuid(),
                Label = request.Label,
                UserId = user.Id,
                HouseNo = request.HouseNo,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                City = request.City,
                Province = request.Province,
                Country = "Sri Lanka",
                Zipcode = request.Zipcode,
                Type = request.Type,
                IsDefault = isDefault,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            });

            if (address == null)
            {
                return Result<CreateAddressResponse>.Failure("Failed to add adress", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                UserId = user.Id,
                AddressId = address.Id,
                Label = address.Label,
                HouseNo = address.HouseNo,
                AddressLine1 = address.AddressLine1,
                AddressLine2 = address.AddressLine2,
                City = address.City,
                Province = address.Province,
                Zipcode = address.Zipcode,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Action = AuditLogActions.NewAddressCreated,
                EntityId = address.Id,
                Values = auditLogValues,
                Description = $"User {user.Email} created a new address.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<CreateAddressResponse>.Success(new CreateAddressResponse
            {
                Id = address.Id,
                Label = address.Label,
                HouseNo = address.HouseNo,
                AddressLine1 = address.AddressLine1,
                AddressLine2 = address.AddressLine2,
                City = address.City,
                Province = address.Province,
                Country = address.Country,
                Zipcode = address.Zipcode,
                Type = address.Type,
                IsDefault = address.IsDefault,
                CreatedAt = address.CreatedAt,
                UpdatedAt = address.UpdatedAt
            });
        }
    }
}
