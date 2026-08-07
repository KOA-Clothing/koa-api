using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Commands.Logout
{
    public class LogoutCommand : IRequest<Result<bool>>
    {
        public string? RefreshToken { get; set; }
    }
}
