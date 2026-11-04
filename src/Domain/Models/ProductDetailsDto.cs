using Domain.Enums;

namespace Domain.Models
{
    public class ProductDetailsDto : ProductDto
    {
        public List<ColorDto> Colors { get; set; } = new();
        public List<ProductDetailsImageDto> Images { get; set; } = new();
        public List<ProductDetailsVariantDto> Variants { get; set; } = new();
        public List<ClothingSize> AvailableSizes { get; set; } = new();
        public bool InStock => Variants.Any(v => v.InStock);
        public int TotalAvailableQuantity => Variants.Sum(v => v.AvailableQuantity);
    }
}
