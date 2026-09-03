using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Events.DeleteUser
{
    public record DeleteUserCommand(
        string ClerkId
    ) : IRequest<Result<DeleteUserResponse>>;
}
