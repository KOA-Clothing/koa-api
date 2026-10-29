using Domain.Entities;
using Domain.Enums;

namespace TestSupport.Builders;

public sealed class ProductVariantBuilder
{
    private readonly Product _product = new ProductBuilder().Build();
    private readonly Color _color = new ColorBuilder().Build();
    private readonly ProductVariant _variant;

    public ProductVariantBuilder()
    {
        _variant = new ProductVariant
        {
            Id = Guid.NewGuid(),
            ProductId = _product.Id,
            ColorId = _color.Id,
            Size = ClothingSize.M,
            Sku = $"SKU-{Guid.NewGuid():N}",
            IsActive = false,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
            Product = _product,
            Color = _color,
        };
    }

    public ProductVariantBuilder WithId(Guid id)
    {
        _variant.Id = id;
        return this;
    }

    public ProductVariantBuilder WithProduct(Product product)
    {
        _product.Id = product.Id;
        _product.Name = product.Name;
        _variant.ProductId = product.Id;
        _variant.Product = product;
        return this;
    }

    public ProductVariantBuilder WithColor(Color color)
    {
        _color.Id = color.Id;
        _color.Name = color.Name;
        _color.HexCode = color.HexCode;
        _variant.ColorId = color.Id;
        _variant.Color = color;
        return this;
    }

    public ProductVariantBuilder WithSku(string sku)
    {
        _variant.Sku = sku;
        return this;
    }

    public ProductVariantBuilder WithSize(ClothingSize size)
    {
        _variant.Size = size;
        return this;
    }

    public ProductVariant Build() => _variant;
}
