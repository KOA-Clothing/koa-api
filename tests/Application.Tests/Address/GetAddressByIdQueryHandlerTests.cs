using Application.Users.Queries.GetAddressById;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.Addresses;

public class GetAddressByIdQueryHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IAddressRepository> _addresses = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly GetAddressByIdQueryHanlder _handler;

    public GetAddressByIdQueryHandlerTests()
    {
        _handler = new GetAddressByIdQueryHanlder(_addresses.Object, _users.Object, _userContext);
    }

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(new GetAddressByIdQuery { AddressId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _addresses.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_address_returns_not_found()
    {
        _userContext.UserId = Guid.NewGuid();
        _addresses.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Address?)null);

        var result = await _handler.Handle(new GetAddressByIdQuery { AddressId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.NotFound);
    }

    [Fact]
    public async Task Another_users_address_is_not_exposed()
    {
        _userContext.UserId = Guid.NewGuid();
        var address = new AddressBuilder().WithOwner(Guid.NewGuid()).Build();
        _addresses.Setup(x => x.GetByIdAsync(address.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);

        var result = await _handler.Handle(new GetAddressByIdQuery { AddressId = address.Id }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
    }

    [Fact]
    public async Task Owned_address_is_returned()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        var address = new AddressBuilder().WithOwner(user.Id).AsDefault().Build();
        _addresses.Setup(x => x.GetByIdAsync(address.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);

        var result = await _handler.Handle(new GetAddressByIdQuery { AddressId = address.Id }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(address.Id);
        result.Data.IsDefault.Should().BeTrue();
        result.Data.Country.Should().Be("Sri Lanka");
    }
}
