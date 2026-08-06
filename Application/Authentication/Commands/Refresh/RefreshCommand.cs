using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Commands.Refresh
{
    public class RefreshCommand : IRequest<Result<RefreshResponse>>
    {
        public string RefreshToken { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
    }
}
