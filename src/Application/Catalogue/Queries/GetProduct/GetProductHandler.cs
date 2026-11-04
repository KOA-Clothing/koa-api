using Domain.Behaviors;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;

namespace Application.Catalogue.Queries.GetProduct
{
    public class GetProductHandler : IRequestHandler<GetProductQuery, Result<ProductDetailsDto>>
    {
        private readonly ICatalogueRepository _catalogueRepository;

        public GetProductHandler(ICatalogueRepository catalogueRepository)
        {
            _catalogueRepository = catalogueRepository;
        }

        public async Task<Result<ProductDetailsDto>> Handle(GetProductQuery request, CancellationToken ct)
        {
            var product = await _catalogueRepository.GetProductByIdAsync(request.productId, ct);

            if (product == null)
            {
                return Result<ProductDetailsDto>.Failure("Product not found.", ErrorCodes.NotFound);
            }

            // Only sellable variants drive the colour/size selectors. Soft-deleted rows are excluded
            // by the global query filters and the repository query.
            var variants = product.Variants
                .Where(v => v.IsActive && v.Color is { IsActive: true })
                .OrderBy(v => v.Color.Name)
                .ThenBy(v => v.Size)
                .ToList();

            // One entry per colour, in a stable display order. Images and variants reference these
            // ids instead of embedding their own ColorDto, so colour data is never duplicated.
            var colors = variants
                .Select(v => v.Color)
                .GroupBy(c => c.Id)
                .Select(g => g.First())
                .OrderBy(c => c.Name)
                .Select(MapColor)
                .ToList();

            var colorIds = colors.Select(c => c.Id).ToHashSet();

            var images = product.ProductImages
                .OrderByDescending(img => img.IsPrimary)
                .ThenBy(img => img.CreatedAt)
                .Select(img => new ProductDetailsImageDto
                {
                    Id = img.Id,
                    // Only link images to colours that are actually part of the palette, so the
                    // gallery never references a colour the selector cannot render.
                    ColorId = img.Color is { IsActive: true } && colorIds.Contains(img.Color.Id)
                        ? img.Color.Id
                        : null,
                    ImageUrl = img.ImageUrl,
                    AltText = img.AltText,
                    IsPrimary = img.IsPrimary,
                    CreatedAt = img.CreatedAt,
                    UpdatedAt = img.UpdatedAt
                })
                .ToList();

            var variantDtos = variants.Select(MapVariant).ToList();

            var availableSizes = variants
                .Select(v => v.Size)
                .Distinct()
                .OrderBy(size => size)
                .ToList();

            return Result<ProductDetailsDto>.Success(new ProductDetailsDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Category = product.Category == null ? null! : new CategoryDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                    Description = product.Category.Description,
                    SizeGuideUrl = product.Category.SizeGuideUrl,
                    IsActive = product.Category.IsActive,
                    SortOrder = product.Category.SortOrder,
                    CreatedAt = product.Category.CreatedAt,
                    UpdatedAt = product.Category.UpdatedAt
                },
                Designs = product.ProductDesigns
                    .Where(pd => pd.Design != null)
                    .Select(pd => new DesignDto
                    {
                        Id = pd.Design.Id,
                        Name = pd.Design.Name,
                        Description = pd.Design.Description,
                        IsActive = pd.Design.IsActive,
                        CreatedAt = pd.Design.CreatedAt,
                        UpdatedAt = pd.Design.UpdatedAt
                    }).ToList(),
                Colors = colors,
                Images = images,
                Variants = variantDtos,
                AvailableSizes = availableSizes,
                AgeGroup = product.AgeGroup,
                Gender = product.Gender,
                CostPrice = product.CostPrice,
                DiscountPercentage = product.DiscountPercentage,
                SellingPrice = product.SellingPrice,
                IsActive = product.IsActive,
                IsFeatured = product.IsFeatured,
                Material = product.Material,
                CareInstructions = product.CareInstructions,
                MetaTitle = product.MetaTitle,
                MetaDescription = product.MetaDescription,
                SizeGuide = product.SizeGuide,
                Status = product.Status,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            });
        }

        private static ColorDto MapColor(Domain.Entities.Color color) => new()
        {
            Id = color.Id,
            Name = color.Name,
            HexCode = color.HexCode,
            SwatchImageUrl = color.SwatchImageUrl,
            IsActive = color.IsActive,
            CreatedAt = color.CreatedAt,
            UpdatedAt = color.UpdatedAt
        };

        private static ProductDetailsVariantDto MapVariant(Domain.Entities.ProductVariant variant) => new()
        {
            Id = variant.Id,
            ColorId = variant.ColorId,
            Size = variant.Size,
            Sku = variant.Sku,
            IsActive = variant.IsActive,
            InventoryId = variant.Inventory?.Id ?? Guid.Empty,
            Quantity = variant.Inventory?.Quantity ?? 0,
            ReservedQuantity = variant.Inventory?.ReservedQuantity ?? 0,
            LowStockThreshold = variant.Inventory?.LowStockThreshold,
            CreatedAt = variant.CreatedAt,
            UpdatedAt = variant.UpdatedAt
        };
    }
}
