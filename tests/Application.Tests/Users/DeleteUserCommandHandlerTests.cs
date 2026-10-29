using Application.Users.Events.DeleteUser;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Application.Tests.Users;

public class DeleteUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IRoleRepository> _roles = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly FakeUserContext _userContext = new();
    private readonly DeleteUserCommandHandler _handler;

    public DeleteUserCommandHandlerTests()
    {
        _handler = new DeleteUserCommandHandler(_users.Object, _audit, _roles.Object, _userContext);
    }

    [Fact]
    public async Task Missing_user_returns_not_found()
    {
        _users.Setup(x => x.GetByClerkUserIdAsync("user_clerk_1", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(new DeleteUserCommand("user_clerk_1"), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.UserNotFound);
        _users.Verify(x => x.DeleteAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task Failed_delete_returns_operation_failed_without_audit_log()
    {
        var user = new UserBuilder().WithClerkId("user_clerk_1").Build();
        _users.Setup(x => x.GetByClerkUserIdAsync("user_clerk_1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _users.Setup(x => x.DeleteAsync(user, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(new DeleteUserCommand("user_clerk_1"), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.OperationFailed);
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task User_is_soft_deleted_and_audited()
    {
        var user = new UserBuilder().WithClerkId("user_clerk_1").Build();
        _users.Setup(x => x.GetByClerkUserIdAsync("user_clerk_1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _users.Setup(x => x.DeleteAsync(user, It.IsAny<CancellationToken>()))
            .Returns((User u, CancellationToken _) =>
            {
                u.DeletedAt = DateTimeOffset.UtcNow;
                return Task.FromResult<User?>(u);
            });

        var result = await _handler.Handle(new DeleteUserCommand("user_clerk_1"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.UserId.Should().Be(user.Id);
        result.Data.ClerkId.Should().Be("user_clerk_1");
        result.Data.DeletedAt.Should().NotBeNull();

        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.UserDeleted);
        _audit.Logs[0].EntityId.Should().Be(user.Id);
    }
}
