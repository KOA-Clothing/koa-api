using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;

namespace Application.Users.Queries.Me
{
    public class GetProfileQueryHanlder : IRequestHandler<GetProfileQuery, Result<UserProfileDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserContext _userContext;

        public GetProfileQueryHanlder(
            IUserRepository userRepository, 
            IUserContext userContext
            )
        {
            _userRepository = userRepository;
            _userContext = userContext;
        }

        public async Task<Result<UserProfileDto>> Handle(GetProfileQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();

            if (clerkUserId == string.Empty)
            {
                return Result<UserProfileDto>.Failure("User not authenticated", ErrorCodes.Unauthorized);
            }

            var profile = await _userRepository.GetProfileAsync(clerkUserId, ct);

            if(profile == null)
            {
                return Result<UserProfileDto>.Failure("User not found", ErrorCodes.UserNotFound);
            }

            return Result<UserProfileDto>.Success(profile);
        }
    }
}
