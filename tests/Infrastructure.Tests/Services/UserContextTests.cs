using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using Domain.Interfaces.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using TestSupport.Builders;

namespace Infrastructure.Tests.Services;

public class UserContextTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly HttpContextAccessor _accessor = new();

    private UserContext Create() => new(_accessor, _users.Object);

    private void SetClaims(params Claim[] claims)
    {
        _accessor.HttpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")),
        };
    }

    [Fact]
    public void Missing_http_context_returns_empty_values()
    {
        var context = Create();

        context.GetClerkUserId().Should().BeEmpty();
        context.GetUserEmail().Should().BeEmpty();
        context.GetUserId().Should().Be(Guid.Empty);
        context.GetClientIp().Should().Be("unknown");
    }

    [Fact]
    public void Clerk_user_id_prefers_name_identifier_and_falls_back_to_sub()
    {
        SetClaims(new Claim(ClaimTypes.NameIdentifier, "user_primary"));
        Create().GetClerkUserId().Should().Be("user_primary");

        SetClaims(new Claim(JwtRegisteredClaimNames.Sub, "user_sub"));
        Create().GetClerkUserId().Should().Be("user_sub");
    }

    [Fact]
    public void Email_claim_is_returned()
    {
        SetClaims(new Claim(ClaimTypes.Email, "ada@example.com"));

        Create().GetUserEmail().Should().Be("ada@example.com");
    }

    [Fact]
    public void Client_ip_prefers_first_forwarded_for_address()
    {
        SetClaims();
        _accessor.HttpContext!.Request.Headers["X-Forwarded-For"] = "203.0.113.5, 10.0.0.1";
        _accessor.HttpContext.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.2");

        Create().GetClientIp().Should().Be("203.0.113.5");
    }

    [Fact]
    public void Client_ip_falls_back_to_remote_address()
    {
        SetClaims();
        _accessor.HttpContext!.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.2");

        Create().GetClientIp().Should().Be("10.0.0.2");
    }

    [Fact]
    public void User_id_is_looked_up_by_clerk_id()
    {
        var user = new UserBuilder().WithClerkId("user_clerk_1").Build();
        SetClaims(new Claim(ClaimTypes.NameIdentifier, "user_clerk_1"));
        _users.Setup(x => x.GetByClerkUserIdAsync("user_clerk_1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        Create().GetUserId().Should().Be(user.Id);
    }

    [Fact]
    public void User_id_is_empty_when_the_user_row_is_missing()
    {
        SetClaims(new Claim(ClaimTypes.NameIdentifier, "user_clerk_1"));
        _users.Setup(x => x.GetByClerkUserIdAsync("user_clerk_1", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Domain.Entities.User?)null);

        Create().GetUserId().Should().Be(Guid.Empty);
    }
}
