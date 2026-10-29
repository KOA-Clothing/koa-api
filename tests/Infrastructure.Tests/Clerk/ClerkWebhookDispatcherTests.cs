using Domain.Enums;
using Domain.Models.ClerkEvents;
using Domain.Models.ClerkEvents.Sessions;
using Domain.Models.ClerkEvents.Users;
using Infrastructure.Clerk;

namespace Infrastructure.Tests.Clerk;

public class ClerkWebhookDispatcherTests
{
    private readonly ClerkWebhookDispatcher _dispatcher = new();

    [Fact]
    public void Missing_type_returns_null()
    {
        _dispatcher.ParseEvent("""{"data":{"id":"x"}}""").Should().BeNull();
    }

    [Fact]
    public void Unknown_type_returns_null()
    {
        _dispatcher.ParseEvent("""{"type":"organization.created","data":{}}""").Should().BeNull();
    }

    [Theory]
    [InlineData("user.created")]
    [InlineData("user.updated")]
    [InlineData("user.deleted")]
    public void User_events_are_deserialized_with_external_accounts(string type)
    {
        var payload = $$"""
        {
          "type": "{{type}}",
          "data": {
            "id": "user_clerk_1",
            "first_name": "Ada",
            "last_name": "Lovelace",
            "image_url": "https://images.local/ada.png",
            "password_enabled": true,
            "primary_email_address_id": "email_1",
            "email_addresses": [
              { "email_address": "ada@example.com" }
            ],
            "external_accounts": [
              {
                "id": "ext_1",
                "provider": "oauth_google",
                "provider_user_id": "google_123",
                "email_address": "ada@example.com"
              }
            ]
          }
        }
        """;

        var result = _dispatcher.ParseEvent(payload);

        var evt = result.Should().BeOfType<ClerkWebhookEvent<ClerkUserPayload>>().Subject;
        evt.Type.Should().Be(type);
        evt.Data.Id.Should().Be("user_clerk_1");
        evt.Data.FirstName.Should().Be("Ada");
        evt.Data.ProfileImageUrl.Should().Be("https://images.local/ada.png");
        evt.Data.EmailAddresses.Should().ContainSingle();
        evt.Data.EmailAddresses[0].EmailAddress.Should().Be("ada@example.com");
        evt.Data.ExternalAccounts.Should().ContainSingle();
        evt.Data.ExternalAccounts[0].Provider.Should().Be(SsoProvider.GOOGLE);
        evt.Data.ExternalAccounts[0].ProviderUserId.Should().Be("google_123");
    }

    [Theory]
    [InlineData("session.created")]
    [InlineData("session.ended")]
    [InlineData("session.pending")]
    [InlineData("session.revoked")]
    [InlineData("session.removed")]
    public void Session_events_are_deserialized(string type)
    {
        var payload = $$"""
        {
          "type": "{{type}}",
          "data": {
            "id": "sess_1",
            "user_id": "user_clerk_1",
            "client_id": "client_1",
            "status": "active",
            "created_at": 1700000000000,
            "expire_at": 1700003600000,
            "abandon_at": 1700000600000,
            "latest_activity": {
              "browser_name": "Chrome",
              "browser_version": "130",
              "device_type": "desktop",
              "ip_address": "203.0.113.5",
              "city": "Colombo",
              "country": "LK",
              "is_mobile": false
            }
          }
        }
        """;

        var result = _dispatcher.ParseEvent(payload);

        var evt = result.Should().BeOfType<ClerkWebhookEvent<ClerkSessionPayload>>().Subject;
        evt.Type.Should().Be(type);
        evt.Data.Id.Should().Be("sess_1");
        evt.Data.UserId.Should().Be("user_clerk_1");
        evt.Data.ClientId.Should().Be("client_1");
        evt.Data.CreatedAt.Should().Be(1_700_000_000_000);
        evt.Data.ExpireAt.Should().Be(1_700_003_600_000);
        evt.Data.AbandonAt.Should().Be(1_700_000_600_000);
        evt.Data.LatestActivity.Should().NotBeNull();
        evt.Data.LatestActivity!.BrowserName.Should().Be("Chrome");
        evt.Data.LatestActivity.IpAddress.Should().Be("203.0.113.5");
        evt.Data.LatestActivity.IsMobile.Should().BeFalse();
    }
}
