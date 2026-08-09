using Application.Users.Queries.GetAllAddresses;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Queries.GetAddressById
{
    public class GetAddressByIdHanlder : IRequestHandler<GetAddressByIdCommand, Result<GetAddressByIdResponse>>
    {
        private readonly IAddressRepository _addressRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserContext _userContext;

        public GetAddressByIdHanlder(
            IAddressRepository addressRepository,
            IUserRepository userRepository,
            IUserContext userContext
            )
        {
            _addressRepository = addressRepository;
            _userRepository = userRepository;
            _userContext = userContext;
        }

        public async Task<Result<GetAddressByIdResponse>> Handle(GetAddressByIdCommand request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            if(userId == Guid.Empty)
            {
                return Result<GetAddressByIdResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var address = await _addressRepository.GetByIdAsync(request.AddressId, ct);

            if(address == null)
            {
                return Result<GetAddressByIdResponse>.Failure("Address Not Found.", ErrorCodes.NotFound);
            }

            if(address.UserId !=  userId)
            {
                return Result<GetAddressByIdResponse>.Failure("Unauthorized access", ErrorCodes.Unauthorized);
            }

            return Result<GetAddressByIdResponse>.Success(new GetAddressByIdResponse
            {
                Id = address.Id,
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
                UpdatedAt = address.UpdatedAt,
            });
        }
    }
}
