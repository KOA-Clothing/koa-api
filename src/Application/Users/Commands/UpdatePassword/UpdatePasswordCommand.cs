using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Application.Users.Commands.UpdatePassword
{
    public record UpdatePasswordCommand(
        string Password
        ) : IRequest<Result<UpdatePasswordResponse>>;
}
