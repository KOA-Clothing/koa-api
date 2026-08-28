using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.CreateUser
{
    public record CreateUserCommand(
        string ClerkId,
        string Email,
        string FirstName,
        string LastName
    ) : IRequest<Result<CreateUserResponse>>;
}
