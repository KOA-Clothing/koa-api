using Domain.Behaviors;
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
        bool PasswordEnabled
    ) : IRequest<Result<CreateUserResponse>>;
}
