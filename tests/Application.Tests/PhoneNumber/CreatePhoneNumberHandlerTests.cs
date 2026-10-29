using Application.PhoneNumber.Commands.Create;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.PhoneNumbers;

public class CreatePhoneNumberHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IPhoneNumberRepository> _phoneNumbers = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly CreatePhoneNumberHandler _handler;

    public CreatePhoneNumberHandlerTests()
    {
        _handler = new CreatePhoneNumberHandler(_userContext, _phoneNumbers.Object, _audit, _users.Object);
    }

    private static CreatePhoneNumberCommand Command() => new()
    {
        Label = "Mobile",
        PhoneNumber = "771234567",
        Type = Domain.Enums.PhoneNumberType.MOBILE,
    };

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _users.VerifyNoOtherCalls();
        _phoneNumbers.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_user_is_reported()
    {
        _users.Setup(x => x.GetByClerkUserIdAsync(_userContext.ClerkUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.UserNotFound);
        _phoneNumbers.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task First_phone_number_becomes_default_and_is_audited()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _phoneNumbers.Setup(x => x.GetCountAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        PhoneNumber? persisted = null;
        _phoneNumbers.Setup(x => x.AddAsync(It.IsAny<PhoneNumber>(), It.IsAny<CancellationToken>()))
            .Callback<PhoneNumber, CancellationToken>((p, _) => persisted = p)
            .Returns((PhoneNumber p, CancellationToken _) => Task.FromResult<PhoneNumber?>(p));

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.IsDefault.Should().BeTrue();
        result.Data.CountryCode.Should().Be("+94");
        result.Data.IsVerified.Should().BeFalse();
        result.Data.IsActive.Should().BeTrue();
        persisted.Should().NotBeNull();
        persisted!.UserId.Should().Be(user.Id);

        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.NewPhoneNumberCreated);
        _audit.Logs[0].EntityId.Should().Be(persisted.Id);
    }

    [Fact]
    public async Task Later_phone_number_is_not_default()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _phoneNumbers.Setup(x => x.GetCountAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);
        _phoneNumbers.Setup(x => x.AddAsync(It.IsAny<PhoneNumber>(), It.IsAny<CancellationToken>()))
            .Returns((PhoneNumber p, CancellationToken _) => Task.FromResult<PhoneNumber?>(p));

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.IsDefault.Should().BeFalse();
    }

    [Fact]
    public async Task Repository_failure_returns_internal_error()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _phoneNumbers.Setup(x => x.GetCountAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _phoneNumbers.Setup(x => x.AddAsync(It.IsAny<PhoneNumber>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PhoneNumber?)null);

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.InternalError);
        _audit.Logs.Should().BeEmpty();
    }
}
