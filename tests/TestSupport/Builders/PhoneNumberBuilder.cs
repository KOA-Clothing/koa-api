using Domain.Entities;
using Domain.Enums;

namespace TestSupport.Builders;

public sealed class PhoneNumberBuilder
{
    private readonly PhoneNumber _phoneNumber = new()
    {
        Id = Guid.NewGuid(),
        UserId = Guid.NewGuid(),
        Label = "Mobile",
        PhoneNo = "771234567",
        CountryCode = "+94",
        Type = PhoneNumberType.MOBILE,
        IsDefault = false,
        IsVerified = false,
        IsActive = true,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow,
    };

    public PhoneNumberBuilder WithId(Guid id)
    {
        _phoneNumber.Id = id;
        return this;
    }

    public PhoneNumberBuilder WithOwner(Guid userId)
    {
        _phoneNumber.UserId = userId;
        return this;
    }

    public PhoneNumberBuilder WithNumber(string phoneNumber)
    {
        _phoneNumber.PhoneNo = phoneNumber;
        return this;
    }

    public PhoneNumberBuilder WithLabel(string label)
    {
        _phoneNumber.Label = label;
        return this;
    }

    public PhoneNumberBuilder AsDefault()
    {
        _phoneNumber.IsDefault = true;
        return this;
    }

    public PhoneNumberBuilder Deleted(DateTimeOffset? at = null)
    {
        _phoneNumber.DeletedAt = at ?? DateTimeOffset.UtcNow;
        return this;
    }

    public PhoneNumber Build() => _phoneNumber;
}
