using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;

namespace Application.Authentication.Queries.Me
{
    public class GetMyProfileHanlder : IRequestHandler<GetMyProfileQuery, Result<GetMyProfileResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserContext _userContext;

        public GetMyProfileHanlder(
            IUserRepository userRepository, 
            IUserContext userContext
            )
        {
            _userRepository = userRepository;
            _userContext = userContext;
        }

        public async Task<Result<GetMyProfileResponse>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
        {
            var userId = _userContext.GetUserId();

            if(userId == Guid.Empty)
            {
                return Result<GetMyProfileResponse>.Failure("User not authenticated", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                return Result<GetMyProfileResponse>.Failure("User not found", ErrorCodes.UserNotFound);
            }

            return Result<GetMyProfileResponse>.Success(new GetMyProfileResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.Name,
            });
        }
    }
}
