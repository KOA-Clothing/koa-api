using Application.PhoneNumber.Commands.Update;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.PhoneNumbers;

public class UpdatePhoneNumberHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IPhoneNumberRepository> _phoneNumbers = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly UpdatePhoneNumberHandler _handler;

    public UpdatePhoneNumberHandlerTests()
    {
        _handler = new UpdatePhoneNumberHandler(_phoneNumbers.Object, _userContext, _audit, _users.Object);
    }

    private static UpdatePhoneNumberCommand Command(Guid id) => new()
    {
        PhoneNumberId = id,
        Label = "Work",
        PhoneNumber = "779999999",
        Type = Domain.Enums.PhoneNumberType.WORK,
    };

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(Command(Guid.NewGuid()), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _phoneNumbers.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_user_is_reported()
    {
        _users.Setup(x => x.GetByClerkUserIdAsync(_userContext.ClerkUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(Command(Guid.NewGuid()), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.UserNotFound);
        _phoneNumbers.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_phone_number_returns_not_found()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _phoneNumbers.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PhoneNumber?)null);

        var result = await _handler.Handle(Command(Guid.NewGuid()), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.NotFound);
    }

    [Fact]
    public async Task User_cannot_update_another_users_phone_number()
    {
        var user = new UserBuilder().Build();
        var otherUsersNumber = new PhoneNumberBuilder().WithOwner(Guid.NewGuid()).Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _phoneNumbers.Setup(x => x.GetByIdAsync(otherUsersNumber.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(otherUsersNumber);

        var result = await _handler.Handle(Command(otherUsersNumber.Id), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _phoneNumbers.Verify(x => x.UpdateAsync(It.IsAny<PhoneNumber>(), It.IsAny<CancellationToken>()), Times.Never);
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task Owned_phone_number_is_updated_and_audited()
    {
        var user = new UserBuilder().Build();
        var phoneNumber = new PhoneNumberBuilder().WithOwner(user.Id).Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _phoneNumbers.Setup(x => x.GetByIdAsync(phoneNumber.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(phoneNumber);
        _phoneNumbers.Setup(x => x.UpdateAsync(It.IsAny<PhoneNumber>(), It.IsAny<CancellationToken>()))
            .Returns((PhoneNumber p, CancellationToken _) => Task.FromResult<PhoneNumber?>(p));

        var result = await _handler.Handle(Command(phoneNumber.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Label.Should().Be("Work");
        result.Data.PhoneNumber.Should().Be("779999999");
        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.PhoneNumberUpdated);
        _audit.Logs[0].EntityId.Should().Be(phoneNumber.Id);
    }

    [Fact]
    public async Task Repository_failure_returns_internal_error()
    {
        var user = new UserBuilder().Build();
        var phoneNumber = new PhoneNumberBuilder().WithOwner(user.Id).Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _phoneNumbers.Setup(x => x.GetByIdAsync(phoneNumber.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(phoneNumber);
        _phoneNumbers.Setup(x => x.UpdateAsync(It.IsAny<PhoneNumber>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PhoneNumber?)null);

        var result = await _handler.Handle(Command(phoneNumber.Id), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.InternalError);
        _audit.Logs.Should().BeEmpty();
    }
}
