using Application.Address.Commands.Update;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.Addresses;

public class UpdateAddressHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IAddressRepository> _addresses = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly UpdateAddressHandler _handler;

    public UpdateAddressHandlerTests()
    {
        _handler = new UpdateAddressHandler(_userContext, _addresses.Object, _audit, _users.Object);
    }

    private static UpdateAddressCommand Command(Guid addressId) => new()
    {
        AddressId = addressId,
        Label = "Work",
        HouseNo = "7",
        AddressLine1 = "2 Updated Road",
        City = "Kandy",
        Province = "Central",
        Zipcode = "20000",
        Type = Domain.Enums.AddressType.BILLING,
    };

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(Command(Guid.NewGuid()), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _users.VerifyNoOtherCalls();
        _addresses.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_user_is_reported()
    {
        _users.Setup(x => x.GetByClerkUserIdAsync(_userContext.ClerkUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _handler.Handle(Command(Guid.NewGuid()), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.UserNotFound);
        _addresses.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_address_returns_not_found()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _addresses.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Address?)null);

        var result = await _handler.Handle(Command(Guid.NewGuid()), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.NotFound);
    }

    [Fact]
    public async Task User_cannot_update_another_users_address()
    {
        var user = new UserBuilder().Build();
        var otherUsersAddress = new AddressBuilder().WithOwner(Guid.NewGuid()).Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _addresses.Setup(x => x.GetByIdAsync(otherUsersAddress.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(otherUsersAddress);

        var result = await _handler.Handle(Command(otherUsersAddress.Id), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _addresses.Verify(x => x.UpdateAsync(It.IsAny<Address>(), It.IsAny<CancellationToken>()), Times.Never);
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task Owned_address_is_updated_and_audited()
    {
        var user = new UserBuilder().Build();
        var address = new AddressBuilder().WithOwner(user.Id).Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _addresses.Setup(x => x.GetByIdAsync(address.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);
        _addresses.Setup(x => x.UpdateAsync(It.IsAny<Address>(), It.IsAny<CancellationToken>()))
            .Returns((Address a, CancellationToken _) => Task.FromResult<Address?>(a));

        var result = await _handler.Handle(Command(address.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Label.Should().Be("Work");
        result.Data.City.Should().Be("Kandy");
        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.AddressUpdated);
        _audit.Logs[0].EntityId.Should().Be(address.Id);
    }

    [Fact]
    public async Task Repository_failure_returns_internal_error()
    {
        var user = new UserBuilder().Build();
        var address = new AddressBuilder().WithOwner(user.Id).Build();
        _userContext.ForUser(user);
        _users.Setup(x => x.GetByClerkUserIdAsync(user.ClerkId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _addresses.Setup(x => x.GetByIdAsync(address.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);
        _addresses.Setup(x => x.UpdateAsync(It.IsAny<Address>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Address?)null);

        var result = await _handler.Handle(Command(address.Id), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.InternalError);
        _audit.Logs.Should().BeEmpty();
    }
}
