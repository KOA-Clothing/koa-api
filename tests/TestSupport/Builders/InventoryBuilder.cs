using Domain.Entities;

namespace TestSupport.Builders;

public sealed class InventoryBuilder
{
    private readonly Inventory _inventory = new()
    {
        Id = Guid.NewGuid(),
        VariantId = Guid.NewGuid(),
        Quantity = 0,
        ReservedQuantity = 0,
        LowStockThreshold = 5,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow,
    };

    public InventoryBuilder WithId(Guid id)
    {
        _inventory.Id = id;
        return this;
    }

    public InventoryBuilder WithVariant(Guid variantId)
    {
        _inventory.VariantId = variantId;
        return this;
    }

    public InventoryBuilder WithQuantity(int quantity)
    {
        _inventory.Quantity = quantity;
        return this;
    }

    public InventoryBuilder Deleted(DateTimeOffset? at = null)
    {
        _inventory.DeletedAt = at ?? DateTimeOffset.UtcNow;
        return this;
    }

    public Inventory Build() => _inventory;
}
