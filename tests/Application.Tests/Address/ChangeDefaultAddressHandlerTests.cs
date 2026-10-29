using Application.Users.Commands.ChangeDefaultAddress;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.Addresses;

public class ChangeDefaultAddressHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IAddressRepository> _addresses = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly ChangeDefaultAddressHanlder _handler;

    public ChangeDefaultAddressHandlerTests()
    {
        _handler = new ChangeDefaultAddressHanlder(_addresses.Object, _users.Object, _userContext, _audit);
    }

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(new ChangeDefaultAddressCommand { NewDefaultAddressId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _users.VerifyNoOtherCalls();
        _addresses.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_user_is_reported()
    {
        _users.Setup(x => x.GetByClerkUserIdAsync(_userContext.ClerkUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(new ChangeDefaultAddressCommand { NewDefaultAddressId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.UserNotFound);
        _addresses.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task First_default_address_does_not_require_a_previous_default()
    {
        var user = new UserBuilder().Build();
        var address = new AddressBuilder().WithOwner(user.Id).AsDefault().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _addresses.Setup(x => x.GetDefaultAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Address?)null);
        _addresses.Setup(x => x.ChangeDefaultAsync(user.Id, address.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);

        var result = await _handler.Handle(new ChangeDefaultAddressCommand { NewDefaultAddressId = address.Id }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.AddressId.Should().Be(address.Id);
        result.Data.IsDefault.Should().BeTrue();
        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.DefaultAddressChanged);
    }

    [Fact]
    public async Task Response_contains_the_new_address_id_not_the_user_id()
    {
        var user = new UserBuilder().Build();
        var previous = new AddressBuilder().WithOwner(user.Id).AsDefault().Build();
        var newDefault = new AddressBuilder().WithOwner(user.Id).AsDefault().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _addresses.Setup(x => x.GetDefaultAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(previous);
        _addresses.Setup(x => x.ChangeDefaultAsync(user.Id, newDefault.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newDefault);

        var result = await _handler.Handle(new ChangeDefaultAddressCommand { NewDefaultAddressId = newDefault.Id }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.AddressId.Should().Be(newDefault.Id);
        result.Data.AddressId.Should().NotBe(newDefault.UserId);
    }

    [Fact]
    public async Task Repository_failure_returns_internal_error_and_writes_no_audit_log()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _addresses.Setup(x => x.GetDefaultAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AddressBuilder().WithOwner(user.Id).AsDefault().Build());
        _addresses.Setup(x => x.ChangeDefaultAsync(user.Id, It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Address?)null);

        var result = await _handler.Handle(new ChangeDefaultAddressCommand { NewDefaultAddressId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.InternalError);
        _audit.Logs.Should().BeEmpty();
    }
}

internal static class AddressTestExtensions
{
    public static Domain.Entities.Address Deleted(this Domain.Entities.Address address)
    {
        address.DeletedAt = DateTimeOffset.UtcNow;
        return address;
    }
}
