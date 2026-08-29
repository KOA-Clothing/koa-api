using Domain.Entities;
using Domain.Models.ClerkEvents;
using Domain.Models.ClerkEvents.Sessions;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Sessions.EventHandlers
{
    public class ClerkSessionEventHandler : INotificationHandler<ClerkWebhookEvent<ClerkSessionPayload>>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ClerkSessionEventHandler> _logger;

        public ClerkSessionEventHandler(ApplicationDbContext context, ILogger<ClerkSessionEventHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task Handle(ClerkWebhookEvent<ClerkSessionPayload> notification, CancellationToken cancellationToken)
        {
            var data = notification.Data;

            switch (notification.Type)
            {
                case "session.created":
                    var session = new UserSession
                    {
                        //UserId = data.UserId,
                        //ClientId = data.ClientId,
                        //Status = data.Status,
                        CreatedAt = DateTimeOffset.FromUnixTimeMilliseconds(data.CreatedAt).UtcDateTime,
                        ExpiresAt = DateTimeOffset.FromUnixTimeMilliseconds(data.ExpireAt).UtcDateTime,
                        AbandonedAt = data.AbandonAt.HasValue
                            ? DateTimeOffset.FromUnixTimeMilliseconds(data.AbandonAt.Value).UtcDateTime
                            : null,
                        IpAddress = data.LatestActivity?.IpAddress,
                        BrowserName = data.LatestActivity?.BrowserName,
                        BrowserVersion = data.LatestActivity?.BrowserVersion,
                        DeviceType = data.LatestActivity?.DeviceType,
                        City = data.LatestActivity?.City,
                        Country = data.LatestActivity?.Country,
                        IsMobile = data.LatestActivity?.IsMobile ?? false
                    };

                    _context.UserSessions.Add(session);
                    await _context.SaveChangesAsync(cancellationToken);
                    break;

                case "session.ended":
                case "session.revoked":
                case "session.removed":
                    var existingSession = await _context.UserSessions
                        .FirstOrDefaultAsync(cancellationToken);

                    if (existingSession != null)
                    {
                        //existingSession.Status = data.Status;
                        _context.UserSessions.Update(existingSession);
                        await _context.SaveChangesAsync(cancellationToken);
                    }
                    break;

                default:
                    _logger.LogWarning("Unhandled session event type: {Type}", notification.Type);
                    break;
            }
        }
    }
}