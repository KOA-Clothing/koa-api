using Application.Users.Queries.GetAddressById;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Queries.GetById
{
    public class GetPhoneNumberByIdQueryHandler : IRequestHandler<GetPhoneNumberByIdQuery, Result<GetPhoneNumberByIdResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IPhoneNumberRepository _phoneNumberRepository;

        public GetPhoneNumberByIdQueryHandler(
            IUserContext userContext,
            IPhoneNumberRepository phoneNumberRepository
            )
        {
            _userContext = userContext;
            _phoneNumberRepository = phoneNumberRepository;
        }

        public async Task<Result<GetPhoneNumberByIdResponse>> Handle(GetPhoneNumberByIdQuery request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            if (userId == Guid.Empty)
            {
                return Result<GetPhoneNumberByIdResponse>.Failure("Unauthorized.", ErrorCodes.Unauthorized);
            }

            var phoneNumber = await _phoneNumberRepository.GetByIdAsync(request.PhoneNumberId, ct);

            if (phoneNumber == null)
            {
                return Result<GetPhoneNumberByIdResponse>.Failure("Address Not Found.", ErrorCodes.NotFound);
            }

            if (phoneNumber.UserId != userId)
            {
                return Result<GetPhoneNumberByIdResponse>.Failure("Unauthorized access", ErrorCodes.Unauthorized);
            }

            return Result<GetPhoneNumberByIdResponse>.Success(new GetPhoneNumberByIdResponse
            {
                Id = phoneNumber.Id,
                PhoneNumber = phoneNumber.PhoneNo,
                CountryCode = phoneNumber.CountryCode ?? "+94",
                Type = phoneNumber.Type,
                IsDefault = phoneNumber.IsDefault,
                IsVerified = phoneNumber.IsVerified,
                IsActive = phoneNumber.IsActive,
                CreatedAt = phoneNumber.CreatedAt,
                UpdatedAt = phoneNumber.UpdatedAt
            });
        }
    }
}
