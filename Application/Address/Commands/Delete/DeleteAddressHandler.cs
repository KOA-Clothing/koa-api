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

namespace Application.Address.Commands.Delete
{
    public class DeleteAddressHandler : IRequestHandler<DeleteAddressCommand, Result<DeleteAddressResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IUserContext _userContext;

        public DeleteAddressHandler(
            IUserRepository userRepository,
            IUserContext userContext,
            IAddressRepository addressRepository
            )
        {
            _userRepository = userRepository;
            _userContext = userContext;
            _addressRepository = addressRepository;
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

            // after implementing the orders table, set the last used orderID as the primary for this user if he deletes
            return Result<DeleteAddressResponse>.Success(new DeleteAddressResponse
            {
                AddressId = deleted.Id,
                DeletedAt = deleted.DeletedAt,
            });
        }
    }
}
