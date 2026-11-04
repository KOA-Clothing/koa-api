using Domain.Enums;

namespace Domain.Models
{
    /// <summary>
    /// A buyable colour/size combination for the product-details page, including the stock needed
    /// to enforce the add-to-cart quantity limit. The colour data itself lives once in
    /// <see cref="ProductDetailsDto.Colors"/> and is referenced here by <see cref="ColorId"/>.
    /// </summary>
    public class ProductDetailsVariantDto
    {
        public Guid Id { get; set; } // ProductVariant id
        public Guid ColorId { get; set; }
        public ClothingSize Size { get; set; }
        public required string Sku { get; set; }
        public bool IsActive { get; set; }
        public Guid InventoryId { get; set; }
        public int Quantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int? LowStockThreshold { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }

        public int AvailableQuantity => Math.Max(0, Quantity - ReservedQuantity);
        public bool InStock => IsActive && AvailableQuantity > 0;
        public bool IsLowStock =>
            InStock &&
            LowStockThreshold.HasValue &&
            AvailableQuantity <= LowStockThreshold.Value;
    }
}
