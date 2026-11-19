using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Queries.GetAllAddresses
{
    public class GetAllAddressesQueryHandler : IRequestHandler<GetAllAddressesQuery, Result<List<AddressDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IAddressRepository _addressRepository;

        public GetAllAddressesQueryHandler(
            IUserContext userContext,
            IAddressRepository addressRepository
            )
        {
            _userContext = userContext;
            _addressRepository = addressRepository;
        }

        public async Task<Result<List<AddressDto>>> Handle(GetAllAddressesQuery request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            if(userId == Guid.Empty)
            {
                return Result<List<AddressDto>>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var addresses = await _addressRepository.GetAllAsync(userId, ct);

            List<AddressDto> response = addresses.Select(a => new AddressDto
            {
                Id = a.Id,
                Label = a.Label,
                HouseNo = a.HouseNo,
                AddressLine1 = a.AddressLine1,
                AddressLine2 = a.AddressLine2,
                City = a.City,
                Province = a.Province,
                Zipcode = a.Zipcode,
                Country = a.Country,
                Type = a.Type,
                IsDefault = a.IsDefault,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            }).ToList();

            return Result<List<AddressDto>>.Success(response);
        }
    }
}
