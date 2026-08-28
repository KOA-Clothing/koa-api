using Application.Users.Commands.CreateUser;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.UpdateUser
{
    public record UpdateUserCommand(
        string ClerkId,
        string Email,
        string FirstName,
        string LastName
    ) : IRequest<Result<UpdateUserResponse>>;
}
