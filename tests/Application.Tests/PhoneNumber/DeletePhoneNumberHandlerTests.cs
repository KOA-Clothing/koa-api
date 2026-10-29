using Application.PhoneNumber.Commands.Delete;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.PhoneNumbers;

public class DeletePhoneNumberHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IPhoneNumberRepository> _phoneNumbers = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly DeletePhoneNumberHandler _handler;

    public DeletePhoneNumberHandlerTests()
    {
        _handler = new DeletePhoneNumberHandler(_phoneNumbers.Object, _userContext, _audit, _users.Object);
    }

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(new DeletePhoneNumberCommand { PhoneNumberId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _phoneNumbers.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_user_is_reported()
    {
        _users.Setup(x => x.GetByClerkUserIdAsync(_userContext.ClerkUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(new DeletePhoneNumberCommand { PhoneNumberId = Guid.NewGuid() }, CancellationToken.None);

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

        var result = await _handler.Handle(new DeletePhoneNumberCommand { PhoneNumberId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.NotFound);
        _phoneNumbers.Verify(x => x.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task User_cannot_delete_another_users_phone_number()
    {
        var user = new UserBuilder().Build();
        var otherUsersNumber = new PhoneNumberBuilder().WithOwner(Guid.NewGuid()).Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _phoneNumbers.Setup(x => x.GetByIdAsync(otherUsersNumber.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(otherUsersNumber);

        var result = await _handler.Handle(new DeletePhoneNumberCommand { PhoneNumberId = otherUsersNumber.Id }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _phoneNumbers.Verify(x => x.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task Owned_phone_number_is_soft_deleted_and_audited()
    {
        var user = new UserBuilder().Build();
        var phoneNumber = new PhoneNumberBuilder().WithOwner(user.Id).Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _phoneNumbers.Setup(x => x.GetByIdAsync(phoneNumber.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(phoneNumber);
        _phoneNumbers.Setup(x => x.DeleteAsync(phoneNumber.Id, It.IsAny<CancellationToken>()))
            .Returns((Guid _, CancellationToken _) =>
            {
                phoneNumber.DeletedAt = DateTimeOffset.UtcNow;
                return Task.FromResult<PhoneNumber?>(phoneNumber);
            });

        var result = await _handler.Handle(new DeletePhoneNumberCommand { PhoneNumberId = phoneNumber.Id }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.PhoneNumberId.Should().Be(phoneNumber.Id);
        result.Data.DeletedAt.Should().NotBeNull();
        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.PhoneNumberDeleted);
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
        _phoneNumbers.Setup(x => x.DeleteAsync(phoneNumber.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PhoneNumber?)null);

        var result = await _handler.Handle(new DeletePhoneNumberCommand { PhoneNumberId = phoneNumber.Id }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.InternalError);
        _audit.Logs.Should().BeEmpty();
    }
}
