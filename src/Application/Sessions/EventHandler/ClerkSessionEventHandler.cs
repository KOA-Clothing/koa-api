using Application.Sessions.Commands.CreateSession;
using Application.Sessions.Commands.EndSession;
using Application.Sessions.Commands.PendingSession;
using Application.Sessions.Commands.RemoveSession;
using Application.Sessions.Commands.RevokeSession;
using Domain.Enums;
using Domain.Models.ClerkEvents;
using Domain.Models.ClerkEvents.Sessions;
using MediatR;
using Microsoft.Extensions.Logging;
using System;

namespace Application.Sessions.EventHandlers
{
    public class ClerkSessionEventHandler : INotificationHandler<ClerkWebhookEvent<ClerkSessionPayload>>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ClerkSessionEventHandler> _logger;

        public ClerkSessionEventHandler(IMediator mediator, ILogger<ClerkSessionEventHandler> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public async Task Handle(ClerkWebhookEvent<ClerkSessionPayload> notification, CancellationToken cancellationToken)
        {
            var data = notification.Data;

            switch (notification.Type)
            {
                case "session.created":
                    await _mediator.Send(new CreateSessionCommand(
                        data.Id,
                        data.UserId,
                        data.ClientId,
                        SessionStatus.CREATED,
                        data.LatestActivity?.IpAddress,
                        data.LatestActivity?.BrowserName,
                        data.LatestActivity?.BrowserVersion,
                        data.LatestActivity?.DeviceType,
                        data.LatestActivity?.City,
                        data.LatestActivity?.Country,
                        data.LatestActivity?.IsMobile ?? false,
                        DateTimeOffset.FromUnixTimeMilliseconds(data.CreatedAt).UtcDateTime,
                        DateTimeOffset.FromUnixTimeMilliseconds(data.ExpireAt).UtcDateTime,
                        data.AbandonAt.HasValue
                            ? DateTimeOffset.FromUnixTimeMilliseconds(data.AbandonAt.Value).UtcDateTime
                            : null
                    ), cancellationToken);
                    break;

                case "session.ended":
                    await _mediator.Send(new EndSessionCommand(
                        data.Id,
                        data.UserId,
                        data.ClientId,
                        SessionStatus.ENDED
                    ), cancellationToken);
                    break;

                case "session.pending":
                    await _mediator.Send(new PendingSessionCommand(
                        data.Id,
                        data.UserId,
                        data.ClientId,
                        SessionStatus.PENDING
                    ), cancellationToken);
                    break;

                case "session.revoked":
                    await _mediator.Send(new RevokeSessionCommand(
                        data.Id,
                        data.UserId,
                        data.ClientId,
                        SessionStatus.REVOKED
                    ), cancellationToken);
                    break;

                case "session.removed":
                    await _mediator.Send(new RemoveSessionCommand(
                        data.Id,
                        data.UserId,
                        data.ClientId,
                        SessionStatus.REMOVED
                    ), cancellationToken);
                    break;

                default:
                    _logger.LogWarning("Unhandled session event type: {Type}", notification.Type);
                    break;
            }
        }
    }
}
