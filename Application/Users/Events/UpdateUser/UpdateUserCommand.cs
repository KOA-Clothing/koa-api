using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.Events.UpdateUser
{
    public record UpdateUserCommand(
        string ClerkId,
        string Email,
        string FirstName,
        string LastName,
        bool PasswordEnabled
    ) : IRequest<Result<UpdateUserResponse>>;
}
