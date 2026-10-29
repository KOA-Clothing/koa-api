using Application.PhoneNumber.Commands.ChangeDefault;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.PhoneNumbers;

public class ChangeDefaultPhoneNumberHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IPhoneNumberRepository> _phoneNumbers = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly ChangeDefaultPhoneNumberHandler _handler;

    public ChangeDefaultPhoneNumberHandlerTests()
    {
        _handler = new ChangeDefaultPhoneNumberHandler(_userContext, _phoneNumbers.Object, _audit);
    }

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(new ChangeDefaultPhoneNumberCommand { NewDefaultPhoneNumberId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _phoneNumbers.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task First_default_phone_number_does_not_require_a_previous_default()
    {
        var user = new UserBuilder().Build();
        var phoneNumber = new PhoneNumberBuilder().WithOwner(user.Id).AsDefault().Build();
        _userContext.ForUser(user);
        _phoneNumbers.Setup(x => x.GetDefaultAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PhoneNumber?)null);
        _phoneNumbers.Setup(x => x.ChangeDefaultAsync(user.Id, phoneNumber.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(phoneNumber);

        var result = await _handler.Handle(new ChangeDefaultPhoneNumberCommand { NewDefaultPhoneNumberId = phoneNumber.Id }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.PhoneNumberId.Should().Be(phoneNumber.Id);
        result.Data.IsDefault.Should().BeTrue();
        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.DefaultPhoneNumberChanged);
    }

    [Fact]
    public async Task Response_contains_the_new_phone_number_id_not_the_user_id()
    {
        var user = new UserBuilder().Build();
        var previous = new PhoneNumberBuilder().WithOwner(user.Id).AsDefault().Build();
        var newDefault = new PhoneNumberBuilder().WithOwner(user.Id).AsDefault().Build();
        _userContext.ForUser(user);
        _phoneNumbers.Setup(x => x.GetDefaultAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(previous);
        _phoneNumbers.Setup(x => x.ChangeDefaultAsync(user.Id, newDefault.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newDefault);

        var result = await _handler.Handle(new ChangeDefaultPhoneNumberCommand { NewDefaultPhoneNumberId = newDefault.Id }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.PhoneNumberId.Should().Be(newDefault.Id);
        result.Data.PhoneNumberId.Should().NotBe(newDefault.UserId);
    }

    [Fact]
    public async Task Repository_failure_returns_internal_error_and_writes_no_audit_log()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        _phoneNumbers.Setup(x => x.GetDefaultAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PhoneNumberBuilder().WithOwner(user.Id).AsDefault().Build());
        _phoneNumbers.Setup(x => x.ChangeDefaultAsync(user.Id, It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PhoneNumber?)null);

        var result = await _handler.Handle(new ChangeDefaultPhoneNumberCommand { NewDefaultPhoneNumberId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.InternalError);
        _audit.Logs.Should().BeEmpty();
    }
}
