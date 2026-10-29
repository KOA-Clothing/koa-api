using Domain.Behaviors;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Sessions.Commands.RemoveSession
{
    public record RemoveSessionCommand(
        string ClerkSessionId,
        string ClerkUserId,
        string ClerkClientId,
        SessionStatus Status
    ) : IRequest<Result<RemoveSessionResponse>>;
}
