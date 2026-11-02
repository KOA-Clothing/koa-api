using Application.Users.Commands.CreateAddress;
using Application.Users.Queries.GetAllAddresses;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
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
        private readonly IUserRepository _userRepository;

        public GetAllPhoneNumbersQueryHanlder(
            IUserContext userContext,
            IPhoneNumberRepository phoneNumberRepository,
            IUserRepository userRepository
            )
        {
            _userContext = userContext;
            _phoneNumberRepository = phoneNumberRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<List<GetAllPhoneNumbersResponse>>> Handle(GetAllPhoneNumbersQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();

            if (clerkUserId == string.Empty)
            {
                return Result<List<GetAllPhoneNumbersResponse>>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);

            if (user == null)
            {
                return Result<List<GetAllPhoneNumbersResponse>>.Failure("User not found.", ErrorCodes.UserNotFound);
            }

            var phoneNumbers = await _phoneNumberRepository.GetAllAsync(user.Id, ct);

            List<GetAllPhoneNumbersResponse> response = phoneNumbers.Select(pn => new GetAllPhoneNumbersResponse
            {
                Id = pn.Id,
                Label = pn.Label,
                PhoneNumber = pn.PhoneNo,
                CountryCode = pn.CountryCode ?? "+94",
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
