using Domain.Behaviors;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Sessions.Commands.RevokeSession
{
    public record RevokeSessionCommand(
        string ClerkSessionId,
        string ClerkUserId,
        string ClerkClientId,
        SessionStatus Status
    ) : IRequest<Result<RevokeSessionResponse>>;
}
