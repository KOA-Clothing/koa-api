using Application.Users.Events.CreateUser;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UpdateUserResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserContext _userContext;
        private readonly IClerkSyncService _clerkSyncService;
        public UpdateUserCommandHandler(
            IUserRepository userRepository,
            IUserContext userContext,
            IClerkSyncService clerkSyncService
            )
        {
            _userRepository = userRepository;
            _userContext = userContext;
            _clerkSyncService = clerkSyncService;
        }

        public async Task<Result<UpdateUserResponse>> Handle(UpdateUserCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<UpdateUserResponse>.Failure("User not authenticated", ErrorCodes.Unauthorized);
            }

            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);
            if (user == null)
            {
                return Result<UpdateUserResponse>.Failure("User not found", ErrorCodes.UserNotFound);
            }

            await _clerkSyncService.UpdateUserProfileAsync(clerkUserId, request.FirstName, request.LastName, ct);

            return Result<UpdateUserResponse>.Success(new UpdateUserResponse
            {
                UserId = user.Id,
                FirstName = request.FirstName,
                LastName = request.LastName
            });
        }
    }
}
