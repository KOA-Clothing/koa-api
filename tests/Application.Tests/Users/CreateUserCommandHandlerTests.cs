using Application.Users.Events.CreateUser;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces.Repositories;
using Domain.Models.ClerkEvents.Users;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Application.Tests.Users;

public class CreateUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IRoleRepository> _roles = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly FakeUserContext _userContext = new();
    private readonly FakeClerkSyncService _clerk = new();
    private readonly CreateUserCommandHandler _handler;

    public CreateUserCommandHandlerTests()
    {
        _handler = new CreateUserCommandHandler(_users.Object, _audit, _roles.Object, _userContext, _clerk);
    }

    private static CreateUserCommand Command(params ExternalAccountDto[] accounts) => new(
        "user_clerk_1",
        "ada@example.com",
        "Ada",
        "Lovelace",
        "https://images.local/ada.png",
        true,
        accounts.ToList());

    [Fact]
    public async Task Missing_default_role_fails_registration()
    {
        _roles.Setup(x => x.GetDefaultAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((Role?)null);

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.DefaultRoleNotSet);
        _users.Verify(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        _audit.Logs.Should().BeEmpty();
        _clerk.MetadataCalls.Should().BeEmpty();
    }

    [Fact]
    public async Task Failed_insert_returns_registration_failed_without_audit_or_clerk_sync()
    {
        _roles.Setup(x => x.GetDefaultAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RoleBuilder().Build());
        _users.Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.RegistrationFailed);
        _audit.Logs.Should().BeEmpty();
        _clerk.MetadataCalls.Should().BeEmpty();
    }

    [Fact]
    public async Task New_user_gets_default_role_external_accounts_audit_and_clerk_metadata()
    {
        var role = new RoleBuilder().WithName("customer").Build();
        _roles.Setup(x => x.GetDefaultAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);

        User? persisted = null;
        _users.Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns((User u, CancellationToken _) =>
            {
                persisted = u;
                return Task.FromResult<User?>(u);
            });

        var result = await _handler.Handle(
            Command(new ExternalAccountDto
            {
                Provider = SsoProvider.GOOGLE,
                ProviderUserId = "google_1",
                EmailAddress = "ada@example.com",
            }),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.ClerkId.Should().Be("user_clerk_1");
        result.Data.Email.Should().Be("ada@example.com");
        result.Data.RoleId.Should().Be(role.Id);
        result.Data.RoleName.Should().Be("customer");
        result.Data.PasswordEnabled.Should().BeTrue();

        persisted.Should().NotBeNull();
        persisted!.RoleId.Should().Be(role.Id);
        persisted.PasswordEnabled.Should().BeTrue();
        persisted.ExternalAccounts.Should().ContainSingle();
        persisted.ExternalAccounts.Single().Provider.Should().Be(SsoProvider.GOOGLE);
        persisted.ExternalAccounts.Single().ProviderUserId.Should().Be("google_1");

        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.UserRegistered);
        _audit.Logs[0].EntityId.Should().Be(persisted.Id);
        _audit.Logs[0].Values.Should().Contain("GOOGLE").And.NotBeNull();

        _clerk.MetadataCalls.Should().ContainSingle();
        _clerk.MetadataCalls[0].Should().Be((persisted.ClerkId, "customer", false));
    }
}
