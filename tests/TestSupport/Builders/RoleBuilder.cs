using Domain.Entities;

namespace TestSupport.Builders;

public sealed class RoleBuilder
{
    private readonly Role _role = new()
    {
        Id = Guid.NewGuid(),
        Name = "customer",
        Description = "Default customer role",
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow,
    };

    public RoleBuilder WithId(Guid id)
    {
        _role.Id = id;
        return this;
    }

    public RoleBuilder WithName(string name)
    {
        _role.Name = name;
        return this;
    }

    public Role Build() => _role;
}
