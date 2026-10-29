using Domain.Behaviors;
using Domain.Models.ClerkEvents.Users;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Events.CreateUser
{
    public record CreateUserCommand(
        string ClerkId,
        string Email,
        string FirstName,
        string LastName,
        string ProfileImageUrl,
        bool PasswordEnabled,
        List<ExternalAccountDto> ExternalAccounts
    ) : IRequest<Result<CreateUserResponse>>;
}
