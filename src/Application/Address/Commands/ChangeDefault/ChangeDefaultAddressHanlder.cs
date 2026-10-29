using Application.Users.Commands.CreateAddress;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System.Text.Json;

namespace Application.Users.Commands.ChangeDefaultAddress
{
    public class ChangeDefaultAddressHanlder : IRequestHandler<ChangeDefaultAddressCommand, Result<ChangeDefaultAddressResponse>>
    {
        private readonly IAddressRepository _addressRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;

        public ChangeDefaultAddressHanlder(
            IAddressRepository addressRepository,
            IUserRepository userRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _addressRepository = addressRepository;
            _userRepository = userRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ChangeDefaultAddressResponse>> Handle(ChangeDefaultAddressCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();

            if (clerkUserId == string.Empty)
            {
                return Result<ChangeDefaultAddressResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);

            if (user == null)
            {
                return Result<ChangeDefaultAddressResponse>.Failure("User not found.", ErrorCodes.UserNotFound);
            }

            var previousDefault = await _addressRepository.GetDefaultAsync(user.Id, ct);

            var newDefault = await _addressRepository.ChangeDefaultAsync(user.Id, request.NewDefaultAddressId, ct);

            if(newDefault == null)
            {
                return Result<ChangeDefaultAddressResponse>.Failure("Default address changing failed", ErrorCodes.InternalError);
            }

            var clientIp = _userContext.GetClientIp();

            var auditLogValues = JsonSerializer.Serialize(new
            {
                UserId = user.Id,
                previousDefaultAddressId = previousDefault.Id,
                NewDefaultAddressId = newDefault.Id,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Action = AuditLogActions.DefaultAddressChanged,
                EntityId = newDefault.Id,
                Values = auditLogValues,
                Description = $"User {user.Email} changed the default address to {newDefault.Id}.",
                IpAddress = clientIp,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ChangeDefaultAddressResponse>.Success(new ChangeDefaultAddressResponse
            {
                AddressId = newDefault.UserId,
                IsDefault = newDefault.IsDefault,
                UpdatedAt = newDefault.UpdatedAt,
            });
        }
    }
}