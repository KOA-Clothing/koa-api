using Application.ProductVariant.Commands.Create;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.ProductVariants;

public class CreateVariantHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IProductVariantRepository> _variants = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly CreateVariantHandler _handler;

    public CreateVariantHandlerTests()
    {
        _handler = new CreateVariantHandler(_userContext, _variants.Object, _audit);
    }

    private static CreateVariantCommand Command(Guid productId, Guid colorId) => new(
        productId,
        colorId,
        Domain.Enums.ClothingSize.M,
        "SKU-TEST-001");

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(Command(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _variants.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Duplicate_product_color_size_combination_is_rejected()
    {
        var product = new ProductBuilder().Build();
        var color = new ColorBuilder().Build();
        var existing = new ProductVariantBuilder().WithProduct(product).WithColor(color).Build();
        _variants.Setup(x => x.GetByParamsAsync(product.Id, color.Id, Domain.Enums.ClothingSize.M, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var result = await _handler.Handle(Command(product.Id, color.Id), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Conflict);
        _variants.Verify(x => x.CreateAsync(It.IsAny<ProductVariant>(), It.IsAny<CancellationToken>()), Times.Never);
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task Duplicate_sku_is_rejected_even_when_combination_is_new()
    {
        var product = new ProductBuilder().Build();
        var color = new ColorBuilder().Build();
        var existingSku = new ProductVariantBuilder().WithSku("SKU-TEST-001").Build();
        _variants.Setup(x => x.GetByParamsAsync(product.Id, color.Id, Domain.Enums.ClothingSize.M, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductVariant?)null);
        _variants.Setup(x => x.GetBySkuAsync("SKU-TEST-001", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingSku);

        var result = await _handler.Handle(Command(product.Id, color.Id), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Conflict);
        _variants.Verify(x => x.CreateAsync(It.IsAny<ProductVariant>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Repository_failure_returns_operation_failed()
    {
        var product = new ProductBuilder().Build();
        var color = new ColorBuilder().Build();
        _variants.Setup(x => x.GetByParamsAsync(product.Id, color.Id, Domain.Enums.ClothingSize.M, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductVariant?)null);
        _variants.Setup(x => x.GetBySkuAsync("SKU-TEST-001", It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductVariant?)null);
        _variants.Setup(x => x.CreateAsync(It.IsAny<ProductVariant>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductVariant?)null);

        var result = await _handler.Handle(Command(product.Id, color.Id), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.OperationFailed);
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task New_variant_is_created_inactive_and_audited()
    {
        var product = new ProductBuilder().WithName("Linen Shirt").Build();
        var color = new ColorBuilder().WithName("Sand").Build();
        _variants.Setup(x => x.GetByParamsAsync(product.Id, color.Id, Domain.Enums.ClothingSize.M, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductVariant?)null);
        _variants.Setup(x => x.GetBySkuAsync("SKU-TEST-001", It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductVariant?)null);

        ProductVariant? created = null;
        _variants.Setup(x => x.CreateAsync(It.IsAny<ProductVariant>(), It.IsAny<CancellationToken>()))
            .Returns((ProductVariant variant, CancellationToken _) =>
            {
                created = variant;
                variant.Product = product;
                variant.Color = color;
                return Task.FromResult<ProductVariant?>(variant);
            });

        var result = await _handler.Handle(Command(product.Id, color.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Sku.Should().Be("SKU-TEST-001");
        result.Data.IsActive.Should().BeFalse();
        result.Data.Color.Name.Should().Be("Sand");
        created.Should().NotBeNull();
        created!.IsActive.Should().BeFalse();

        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.ProductVariantCreated);
        _audit.Logs[0].EntityId.Should().Be(created.Id);
        _audit.Logs[0].Values.Should().Contain("Linen Shirt").And.Contain("Sand");
    }
}
