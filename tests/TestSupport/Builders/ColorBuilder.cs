using Domain.Entities;

namespace TestSupport.Builders;

public sealed class ColorBuilder
{
    private readonly Color _color = new()
    {
        Id = Guid.NewGuid(),
        Name = "Black",
        HexCode = "000000",
        IsActive = true,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow,
    };

    public ColorBuilder WithId(Guid id)
    {
        _color.Id = id;
        return this;
    }

    public ColorBuilder WithName(string name)
    {
        _color.Name = name;
        return this;
    }

    public Color Build() => _color;
}
