using Application.Users.Events.UpdateUser;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces.Repositories;
using Domain.Models.ClerkEvents.Users;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Application.Tests.Users;

public class UpdateUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IRoleRepository> _roles = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly FakeUserContext _userContext = new();
    private readonly UpdateUserCommandHandler _handler;

    public UpdateUserCommandHandlerTests()
    {
        _handler = new UpdateUserCommandHandler(_users.Object, _audit, _roles.Object, _userContext);
    }

    private static UpdateUserCommand Command(params ExternalAccountDto[] accounts) => new(
        "user_clerk_1",
        "ada.new@example.com",
        "Ada",
        "Byron",
        "https://images.local/ada-new.png",
        true,
        accounts.ToList());

    [Fact]
    public async Task Missing_user_returns_not_found()
    {
        _users.Setup(x => x.GetByClerkUserIdAsync("user_clerk_1", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.UserNotFound);
        _users.Verify(x => x.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task Existing_fields_and_external_accounts_are_updated()
    {
        var user = new UserBuilder()
            .WithClerkId("user_clerk_1")
            .WithExternalAccount(SsoProvider.GOOGLE, "google_keep")
            .WithExternalAccount(SsoProvider.GITHUB, "github_remove")
            .Build();
        _users.Setup(x => x.GetByClerkUserIdAsync("user_clerk_1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _users.Setup(x => x.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns((User u, CancellationToken _) => Task.FromResult<User?>(u));

        var result = await _handler.Handle(
            Command(
                new ExternalAccountDto { Provider = SsoProvider.GOOGLE, ProviderUserId = "google_keep", EmailAddress = "ada@example.com" },
                new ExternalAccountDto { Provider = SsoProvider.APPLE, ProviderUserId = "apple_new", EmailAddress = "ada@example.com" }),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Email.Should().Be("ada.new@example.com");
        result.Data.FirstName.Should().Be("Ada");
        result.Data.LastName.Should().Be("Byron");

        user.FirstName.Should().Be("Ada");
        user.LastName.Should().Be("Byron");
        user.Email.Should().Be("ada.new@example.com");
        user.ProfileImageUrl.Should().Be("https://images.local/ada-new.png");

        user.ExternalAccounts.Should().HaveCount(2);
        user.ExternalAccounts.Should().ContainSingle(a => a.Provider == SsoProvider.GOOGLE && a.ProviderUserId == "google_keep");
        user.ExternalAccounts.Should().ContainSingle(a => a.Provider == SsoProvider.APPLE && a.ProviderUserId == "apple_new");
        user.ExternalAccounts.Should().NotContain(a => a.Provider == SsoProvider.GITHUB);

        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.UserUpdated);
        _audit.Logs[0].EntityId.Should().Be(user.Id);
    }

    [Fact]
    public async Task Failed_update_returns_operation_failed_without_audit_log()
    {
        var user = new UserBuilder().WithClerkId("user_clerk_1").Build();
        _users.Setup(x => x.GetByClerkUserIdAsync("user_clerk_1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _users.Setup(x => x.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.OperationFailed);
        _audit.Logs.Should().BeEmpty();
    }
}
