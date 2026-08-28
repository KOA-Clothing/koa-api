using Application.Users.Queries.GetAllAddresses;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Queries.GetAll
{
    public class GetAllPhoneNumbersQueryHanlder : IRequestHandler<GetAllPhoneNumbersQuery, Result<List<GetAllPhoneNumbersResponse>>>
    {
        private readonly IUserContext _userContext;
        private readonly IPhoneNumberRepository _phoneNumberRepository;
        public GetAllPhoneNumbersQueryHanlder(
            IUserContext userContext,
            IPhoneNumberRepository phoneNumberRepository
            )
        {
            _userContext = userContext;
            _phoneNumberRepository = phoneNumberRepository;
        }

        public async Task<Result<List<GetAllPhoneNumbersResponse>>> Handle(GetAllPhoneNumbersQuery request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            if (userId == Guid.Empty)
            {
                return Result<List<GetAllPhoneNumbersResponse>>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var phoneNumbers = await _phoneNumberRepository.GetAllAsync(userId, ct);

            List<GetAllPhoneNumbersResponse> response = phoneNumbers.Select(pn => new GetAllPhoneNumbersResponse
            {
                Id = pn.Id,
                PhoneNumber = pn.PhoneNo,
                CountryCode = pn.CountryCode,
                Type = pn.Type,
                IsDefault = pn.IsDefault,
                IsVerified = pn.IsVerified,
                IsActive = pn.IsActive,
                CreatedAt = pn.CreatedAt,
                UpdatedAt = pn.UpdatedAt
            }).ToList();

            return Result<List<GetAllPhoneNumbersResponse>>.Success(response);
        }
    }
}
