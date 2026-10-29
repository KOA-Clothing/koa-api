using Application.Sessions.Commands.CreateSession;
using Application.Sessions.Commands.EndSession;
using Application.Sessions.Commands.PendingSession;
using Application.Sessions.Commands.RemoveSession;
using Application.Sessions.Commands.RevokeSession;
using Application.Sessions.EventHandlers;
using Domain.Enums;
using Domain.Models.ClerkEvents;
using Domain.Models.ClerkEvents.Sessions;
using MediatR;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.Tests.Clerk;

public class ClerkSessionEventHandlerTests
{
    private static readonly long CreatedAt = 1_700_000_000_000;
    private static readonly long ExpiresAt = 1_700_003_600_000;
    private static readonly long AbandonAt = 1_700_000_600_000;

    private readonly Mock<IMediator> _mediator = new();
    private readonly ClerkSessionEventHandler _handler;

    public ClerkSessionEventHandlerTests()
    {
        _handler = new ClerkSessionEventHandler(_mediator.Object, NullLogger<ClerkSessionEventHandler>.Instance);
    }

    private static ClerkWebhookEvent<ClerkSessionPayload> Event(string type) => new()
    {
        Type = type,
        Data = new ClerkSessionPayload
        {
            Id = "sess_1",
            UserId = "user_clerk_1",
            ClientId = "client_1",
            Status = "active",
            CreatedAt = CreatedAt,
            ExpireAt = ExpiresAt,
            AbandonAt = AbandonAt,
            LatestActivity = new ClerkSessionActivity
            {
                BrowserName = "Chrome",
                BrowserVersion = "130",
                DeviceType = "desktop",
                IpAddress = "203.0.113.5",
                City = "Colombo",
                Country = "LK",
                IsMobile = false,
            },
        },
    };

    [Fact]
    public async Task Session_created_maps_activity_and_timestamps()
    {
        await _handler.Handle(Event("session.created"), CancellationToken.None);

        _mediator.Verify(m => m.Send(
            It.Is<CreateSessionCommand>(c =>
                c.ClerkSessionId == "sess_1" &&
                c.ClerkUserId == "user_clerk_1" &&
                c.ClerkClientId == "client_1" &&
                c.Status == SessionStatus.CREATED &&
                c.IpAddress == "203.0.113.5" &&
                c.BrowserName == "Chrome" &&
                c.BrowserVersion == "130" &&
                c.DeviceType == "desktop" &&
                c.City == "Colombo" &&
                c.Country == "LK" &&
                c.IsMobile == false &&
                c.CreatedAt == DateTimeOffset.FromUnixTimeMilliseconds(CreatedAt).UtcDateTime &&
                c.ExpiresAt == DateTimeOffset.FromUnixTimeMilliseconds(ExpiresAt).UtcDateTime &&
                c.AbandonedAt == DateTimeOffset.FromUnixTimeMilliseconds(AbandonAt).UtcDateTime),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Session_created_without_activity_uses_defaults()
    {
        var notification = Event("session.created");
        notification.Data.LatestActivity = null;
        notification.Data.AbandonAt = null;

        await _handler.Handle(notification, CancellationToken.None);

        _mediator.Verify(m => m.Send(
            It.Is<CreateSessionCommand>(c =>
                c.IpAddress == null &&
                c.BrowserName == null &&
                c.DeviceType == null &&
                c.IsMobile == false &&
                c.AbandonedAt == null),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("session.ended")]
    [InlineData("session.pending")]
    [InlineData("session.revoked")]
    [InlineData("session.removed")]
    public async Task Lifecycle_events_map_to_their_commands(string type)
    {
        await _handler.Handle(Event(type), CancellationToken.None);

        switch (type)
        {
            case "session.ended":
                _mediator.Verify(m => m.Send(
                    It.Is<EndSessionCommand>(c => c.ClerkSessionId == "sess_1" && c.Status == SessionStatus.ENDED),
                    It.IsAny<CancellationToken>()), Times.Once);
                break;
            case "session.pending":
                _mediator.Verify(m => m.Send(
                    It.Is<PendingSessionCommand>(c => c.ClerkSessionId == "sess_1" && c.Status == SessionStatus.PENDING),
                    It.IsAny<CancellationToken>()), Times.Once);
                break;
            case "session.revoked":
                _mediator.Verify(m => m.Send(
                    It.Is<RevokeSessionCommand>(c => c.ClerkSessionId == "sess_1" && c.Status == SessionStatus.REVOKED),
                    It.IsAny<CancellationToken>()), Times.Once);
                break;
            case "session.removed":
                _mediator.Verify(m => m.Send(
                    It.Is<RemoveSessionCommand>(c => c.ClerkSessionId == "sess_1" && c.Status == SessionStatus.REMOVED),
                    It.IsAny<CancellationToken>()), Times.Once);
                break;
        }
    }

    [Fact]
    public async Task Unknown_event_is_ignored()
    {
        await _handler.Handle(Event("session.unknown"), CancellationToken.None);

        _mediator.Verify(m => m.Send(It.IsAny<CreateSessionCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        _mediator.Verify(m => m.Send(It.IsAny<EndSessionCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        _mediator.Verify(m => m.Send(It.IsAny<PendingSessionCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        _mediator.Verify(m => m.Send(It.IsAny<RevokeSessionCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        _mediator.Verify(m => m.Send(It.IsAny<RemoveSessionCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
