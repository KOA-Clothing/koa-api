using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Commands.VerifyEmail
{
    public class VerifyEmailCommand : IRequest<Result<VerifyEmailResponse>>
    {
        public string Token { get; set; } = string.Empty;
    }
}
