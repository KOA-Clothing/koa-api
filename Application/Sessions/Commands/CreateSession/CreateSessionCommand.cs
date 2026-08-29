using Domain.Behaviors;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Sessions.Commands.CreateSession
{
    public record CreateSessionCommand(
        string ClerkSessionId,
        string ClerkUserId,
        string ClerkClientId,
        SessionStatus Status,
        string? IpAddress,
        string? BrowserName,
        string? BrowserVersion,
        string? DeviceType,
        string? City,
        string? Country,
        bool IsMobile,
        DateTime CreatedAt,
        DateTime ExpiresAt,
        DateTime? AbandonedAt
    ) : IRequest<Result<CreateSessionResponse>>;
}
