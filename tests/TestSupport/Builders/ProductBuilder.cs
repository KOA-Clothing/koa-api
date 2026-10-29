using Domain.Entities;

namespace TestSupport.Builders;

public sealed class ProductBuilder
{
    private readonly Product _product = new()
    {
        Id = Guid.NewGuid(),
        Name = "Test Product",
        CategoryId = Guid.NewGuid(),
        CostPrice = 10m,
        SellingPrice = 20m,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow,
    };

    public ProductBuilder WithId(Guid id)
    {
        _product.Id = id;
        return this;
    }

    public ProductBuilder WithName(string name)
    {
        _product.Name = name;
        return this;
    }

    public ProductBuilder WithCategory(Guid categoryId)
    {
        _product.CategoryId = categoryId;
        return this;
    }

    public Product Build() => _product;
}
