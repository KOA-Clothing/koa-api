using Application.PhoneNumber.Queries.GetById;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.PhoneNumbers;

public class GetPhoneNumberByIdQueryHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IPhoneNumberRepository> _phoneNumbers = new();
    private readonly GetPhoneNumberByIdQueryHandler _handler;

    public GetPhoneNumberByIdQueryHandlerTests()
    {
        _handler = new GetPhoneNumberByIdQueryHandler(_userContext, _phoneNumbers.Object);
    }

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(new GetPhoneNumberByIdQuery { PhoneNumberId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _phoneNumbers.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_phone_number_returns_not_found()
    {
        _userContext.UserId = Guid.NewGuid();
        _phoneNumbers.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PhoneNumber?)null);

        var result = await _handler.Handle(new GetPhoneNumberByIdQuery { PhoneNumberId = Guid.NewGuid() }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.NotFound);
    }

    [Fact]
    public async Task Another_users_phone_number_is_not_exposed()
    {
        _userContext.UserId = Guid.NewGuid();
        var phoneNumber = new PhoneNumberBuilder().WithOwner(Guid.NewGuid()).Build();
        _phoneNumbers.Setup(x => x.GetByIdAsync(phoneNumber.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(phoneNumber);

        var result = await _handler.Handle(new GetPhoneNumberByIdQuery { PhoneNumberId = phoneNumber.Id }, CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
    }

    [Fact]
    public async Task Owned_phone_number_is_returned()
    {
        var user = new UserBuilder().Build();
        _userContext.ForUser(user);
        var phoneNumber = new PhoneNumberBuilder().WithOwner(user.Id).AsDefault().Build();
        _phoneNumbers.Setup(x => x.GetByIdAsync(phoneNumber.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(phoneNumber);

        var result = await _handler.Handle(new GetPhoneNumberByIdQuery { PhoneNumberId = phoneNumber.Id }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(phoneNumber.Id);
        result.Data.PhoneNumber.Should().Be(phoneNumber.PhoneNo);
        result.Data.IsDefault.Should().BeTrue();
    }
}
