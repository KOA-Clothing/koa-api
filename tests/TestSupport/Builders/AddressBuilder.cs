using Domain.Entities;
using Domain.Enums;

namespace TestSupport.Builders;

public sealed class AddressBuilder
{
    private readonly Address _address = new()
    {
        Id = Guid.NewGuid(),
        UserId = Guid.NewGuid(),
        Label = "Home",
        HouseNo = "42",
        AddressLine1 = "1 Test Street",
        AddressLine2 = "Apt 2",
        City = "Colombo",
        Province = "Western",
        Zipcode = "00100",
        Country = "Sri Lanka",
        Type = AddressType.DELIVERY,
        IsDefault = false,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow,
    };

    public AddressBuilder WithId(Guid id)
    {
        _address.Id = id;
        return this;
    }

    public AddressBuilder WithOwner(Guid userId)
    {
        _address.UserId = userId;
        return this;
    }

    public AddressBuilder WithLabel(string label)
    {
        _address.Label = label;
        return this;
    }

    public AddressBuilder WithCity(string city)
    {
        _address.City = city;
        return this;
    }

    public AddressBuilder AsDefault()
    {
        _address.IsDefault = true;
        return this;
    }

    public AddressBuilder Deleted(DateTimeOffset? at = null)
    {
        _address.DeletedAt = at ?? DateTimeOffset.UtcNow;
        return this;
    }

    public Address Build() => _address;
}
