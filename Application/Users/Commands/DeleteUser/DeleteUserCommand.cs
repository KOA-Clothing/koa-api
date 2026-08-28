using Application.Users.Commands.UpdateUser;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Commands.DeleteUser
{
    public record DeleteUserCommand(
        string ClerkId
    ) : IRequest<Result<DeleteUserResponse>>;
}
