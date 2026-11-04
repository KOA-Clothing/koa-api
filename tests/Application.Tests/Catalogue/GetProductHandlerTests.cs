using Application.Catalogue.Queries.GetProduct;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces.Repositories;

namespace Koa.Tests.Catalogue;

public class GetProductHandlerTests
{
    private readonly Mock<ICatalogueRepository> _catalogue = new();
    private readonly GetProductHandler _handler;

    public GetProductHandlerTests()
    {
        _handler = new GetProductHandler(_catalogue.Object);
    }

    [Fact]
    public async Task Missing_product_returns_not_found()
    {
        _catalogue
            .Setup(x => x.GetProductByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var result = await _handler.Handle(new GetProductQuery(Guid.NewGuid()), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.NotFound);
        result.Data.Should().BeNull();
    }

    [Fact]
    public async Task Colours_are_returned_once_and_variants_reference_them_by_id()
    {
        var product = BuildProduct();
        _catalogue
            .Setup(x => x.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _handler.Handle(new GetProductQuery(product.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        var dto = result.Data!;

        // Black + red; the inactive black/M variant must not add a colour or a size.
        dto.Colors.Should().HaveCount(2);
        dto.Variants.Should().HaveCount(3);
        dto.Variants.Select(v => v.ColorId).Distinct()
            .Should().BeEquivalentTo(dto.Colors.Select(c => c.Id));

        // Distinct sizes across colours, in enum/display order (S before L).
        dto.AvailableSizes.Should().Equal(ClothingSize.S, ClothingSize.L);
    }

    [Fact]
    public async Task Stock_uses_available_quantity_and_caps_the_purchasable_amount()
    {
        var product = BuildProduct();
        _catalogue
            .Setup(x => x.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _handler.Handle(new GetProductQuery(product.Id), CancellationToken.None);

        var dto = result.Data!;
        var blackLarge = dto.Variants.Single(v => v.Sku == "Black-L");
        var blackSmall = dto.Variants.Single(v => v.Sku == "Black-S");
        var redLarge = dto.Variants.Single(v => v.Sku == "Red-L");

        blackLarge.Quantity.Should().Be(10);
        blackLarge.ReservedQuantity.Should().Be(2);
        blackLarge.AvailableQuantity.Should().Be(8);
        blackLarge.InStock.Should().BeTrue();

        blackSmall.AvailableQuantity.Should().Be(0);
        blackSmall.InStock.Should().BeFalse();

        redLarge.AvailableQuantity.Should().Be(4);
        dto.TotalAvailableQuantity.Should().Be(12);
        dto.InStock.Should().BeTrue();
    }

    [Fact]
    public async Task Variant_without_inventory_is_reported_as_out_of_stock()
    {
        var product = BuildProduct();
        product.Variants.First(v => v.Sku == "Black-S").Inventory = null;
        _catalogue
            .Setup(x => x.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _handler.Handle(new GetProductQuery(product.Id), CancellationToken.None);

        var blackSmall = result.Data!.Variants.Single(v => v.Sku == "Black-S");

        blackSmall.InventoryId.Should().Be(Guid.Empty);
        blackSmall.Quantity.Should().Be(0);
        blackSmall.AvailableQuantity.Should().Be(0);
        blackSmall.InStock.Should().BeFalse();
    }

    [Fact]
    public async Task Images_are_ordered_primary_first_and_keep_their_colour_id()
    {
        var product = BuildProduct();
        var secondary = product.ProductImages.Single(i => !i.IsPrimary);
        var primary = product.ProductImages.Single(i => i.IsPrimary);
        secondary.CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-5);

        _catalogue
            .Setup(x => x.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _handler.Handle(new GetProductQuery(product.Id), CancellationToken.None);

        var images = result.Data!.Images;
        images[0].Id.Should().Be(primary.Id);
        images[0].IsPrimary.Should().BeTrue();
        images.Should().OnlyContain(i => i.ColorId != null);
    }

    private static Product BuildProduct()
    {
        var black = new Color
        {
            Id = Guid.NewGuid(),
            Name = "Black",
            HexCode = "000000",
            IsActive = true
        };
        var red = new Color
        {
            Id = Guid.NewGuid(),
            Name = "Red",
            HexCode = "FF0000",
            IsActive = true
        };

        var categoryId = Guid.NewGuid();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Classic Tee",
            CategoryId = categoryId,
            SellingPrice = 20m,
            Status = ProductStatus.Available,
            IsActive = true,
            Category = new Category
            {
                Id = categoryId,
                Name = "Tees"
            }
        };

        product.Variants = new List<ProductVariant>
        {
            CreateVariant(product, black, ClothingSize.L, quantity: 10, reserved: 2),
            CreateVariant(product, black, ClothingSize.S, quantity: 0),
            CreateVariant(product, red, ClothingSize.L, quantity: 4),
            CreateVariant(product, black, ClothingSize.M, quantity: 5, isActive: false)
        };

        product.ProductImages = new List<ProductImage>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                ColorId = black.Id,
                Color = black,
                ImageUrl = "black-1.jpg",
                IsPrimary = false,
                CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-10)
            },
            new()
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                ColorId = red.Id,
                Color = red,
                ImageUrl = "red-1.jpg",
                IsPrimary = true,
                CreatedAt = DateTimeOffset.UtcNow
            }
        };

        return product;
    }

    private static ProductVariant CreateVariant(
        Product product,
        Color color,
        ClothingSize size,
        int quantity,
        int reserved = 0,
        bool isActive = true)
    {
        var variant = new ProductVariant
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            ColorId = color.Id,
            Color = color,
            Size = size,
            Sku = $"{color.Name}-{size}",
            IsActive = isActive
        };

        var inventory = new Inventory
        {
            Id = Guid.NewGuid(),
            VariantId = variant.Id,
            Quantity = quantity,
            ReservedQuantity = reserved,
            LowStockThreshold = 2,
            Variant = variant
        };
        variant.Inventory = inventory;

        return variant;
    }
}
