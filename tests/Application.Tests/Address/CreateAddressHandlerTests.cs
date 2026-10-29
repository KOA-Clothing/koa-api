using Application.Users.Commands.CreateAddress;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.Addresses;

public class CreateAddressHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IAddressRepository> _addresses = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly CreateAddressHandler _handler;

    public CreateAddressHandlerTests()
    {
        _handler = new CreateAddressHandler(_userContext, _addresses.Object, _audit, _users.Object);
    }

    private static CreateAddressCommand Command() => new()
    {
        Label = "Home",
        HouseNo = "42",
        AddressLine1 = "1 Test Street",
        City = "Colombo",
        Province = "Western",
        Zipcode = "00100",
        Type = Domain.Enums.AddressType.DELIVERY,
    };

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _users.VerifyNoOtherCalls();
        _addresses.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_user_is_reported()
    {
        _users.Setup(x => x.GetByClerkUserIdAsync(_userContext.ClerkUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.UserNotFound);
        _addresses.VerifyNoOtherCalls();
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task First_address_becomes_default_and_is_audited()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _addresses.Setup(x => x.GetCountAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        Address? persisted = null;
        _addresses.Setup(x => x.AddAsync(It.IsAny<Address>(), It.IsAny<CancellationToken>()))
            .Callback<Address, CancellationToken>((a, _) => persisted = a)
            .Returns((Address a, CancellationToken _) => Task.FromResult<Address?>(a));

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.IsDefault.Should().BeTrue();
        result.Data.Country.Should().Be("Sri Lanka");
        persisted.Should().NotBeNull();
        persisted!.UserId.Should().Be(user.Id);

        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.NewAddressCreated);
        _audit.Logs[0].EntityId.Should().Be(persisted.Id);
        _audit.Logs[0].IpAddress.Should().Be(_userContext.ClientIp);
    }

    [Fact]
    public async Task Later_address_is_not_default()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _addresses.Setup(x => x.GetCountAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _addresses.Setup(x => x.AddAsync(It.IsAny<Address>(), It.IsAny<CancellationToken>()))
            .Returns((Address a, CancellationToken _) => Task.FromResult<Address?>(a));

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.IsDefault.Should().BeFalse();
    }

    [Fact]
    public async Task Repository_failure_returns_internal_error_and_writes_no_audit_log()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _addresses.Setup(x => x.GetCountAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _addresses.Setup(x => x.AddAsync(It.IsAny<Address>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Address?)null);

        var result = await _handler.Handle(Command(), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.InternalError);
        _audit.Logs.Should().BeEmpty();
    }
}
