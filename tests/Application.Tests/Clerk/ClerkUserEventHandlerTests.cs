using Application.Users.EventHandlers;
using Application.Users.Events.CreateUser;
using Application.Users.Events.DeleteUser;
using Application.Users.Events.UpdateUser;
using Domain.Enums;
using Domain.Models.ClerkEvents;
using Domain.Models.ClerkEvents.Users;
using MediatR;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.Tests.Clerk;

public class ClerkUserEventHandlerTests
{
    private readonly Mock<IMediator> _mediator = new();
    private readonly ClerkUserEventHandler _handler;

    public ClerkUserEventHandlerTests()
    {
        _handler = new ClerkUserEventHandler(_mediator.Object, NullLogger<ClerkUserEventHandler>.Instance);
    }

    private static ClerkWebhookEvent<ClerkUserPayload> Event(string type) => new()
    {
        Type = type,
        Data = new ClerkUserPayload
        {
            Id = "user_clerk_1",
            FirstName = "Ada",
            LastName = "Lovelace",
            ProfileImageUrl = "https://images.local/ada.png",
            PasswordEnabled = true,
            PrimaryEmailAddressId = "email_1",
            EmailAddresses =
            [
                new ClerkEmailAddress { EmailAddress = "ada@example.com" },
                new ClerkEmailAddress { EmailAddress = "secondary@example.com" },
            ],
            ExternalAccounts =
            [
                new ClerkExternalAccount
                {
                    Id = "ext_1",
                    Provider = SsoProvider.GOOGLE,
                    ProviderUserId = "google_123",
                    EmailAddress = "ada@example.com",
                },
            ],
        },
    };

    [Fact]
    public async Task User_created_maps_payload_to_create_command()
    {
        await _handler.Handle(Event("user.created"), CancellationToken.None);

        _mediator.Verify(m => m.Send(
            It.Is<CreateUserCommand>(c =>
                c.ClerkId == "user_clerk_1" &&
                c.Email == "ada@example.com" &&
                c.FirstName == "Ada" &&
                c.LastName == "Lovelace" &&
                c.ProfileImageUrl == "https://images.local/ada.png" &&
                c.PasswordEnabled &&
                c.ExternalAccounts.Count == 1 &&
                c.ExternalAccounts[0].Provider == SsoProvider.GOOGLE &&
                c.ExternalAccounts[0].ProviderUserId == "google_123"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task User_updated_maps_payload_to_update_command()
    {
        await _handler.Handle(Event("user.updated"), CancellationToken.None);

        _mediator.Verify(m => m.Send(
            It.Is<UpdateUserCommand>(c =>
                c.ClerkId == "user_clerk_1" &&
                c.Email == "ada@example.com" &&
                c.FirstName == "Ada" &&
                c.ExternalAccounts.Count == 1),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task User_deleted_maps_payload_to_delete_command()
    {
        await _handler.Handle(Event("user.deleted"), CancellationToken.None);

        _mediator.Verify(m => m.Send(
            It.Is<DeleteUserCommand>(c => c.ClerkId == "user_clerk_1"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Missing_names_and_image_are_mapped_to_empty_strings()
    {
        var notification = Event("user.created");
        notification.Data.FirstName = null;
        notification.Data.LastName = null;
        notification.Data.ProfileImageUrl = null;
        notification.Data.ExternalAccounts = null!;

        await _handler.Handle(notification, CancellationToken.None);

        _mediator.Verify(m => m.Send(
            It.Is<CreateUserCommand>(c =>
                c.FirstName == string.Empty &&
                c.LastName == string.Empty &&
                c.ProfileImageUrl == string.Empty &&
                c.ExternalAccounts.Count == 0),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Unknown_event_is_ignored()
    {
        await _handler.Handle(Event("user.unknown"), CancellationToken.None);

        _mediator.Verify(m => m.Send(It.IsAny<CreateUserCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        _mediator.Verify(m => m.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        _mediator.Verify(m => m.Send(It.IsAny<DeleteUserCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
