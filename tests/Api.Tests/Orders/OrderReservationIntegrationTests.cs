using System.Globalization;
using System.Text.Json;
using Application.Orders.Commands.PlaceOrder;
using Application.Payments.Commands.ProcessPayHereWebhook;
using Api.Tests.Smoke;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.BackgroundJobs;
using Infrastructure.Persistence;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using TestSupport;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Api.Tests.Orders;

[Collection(ApiCollection.Name)]
public class OrderReservationIntegrationTests
{
    private const string MerchantId = "test-merchant";
    private const string MerchantSecret = "test-secret";
    private const string Currency = "LKR";

    private readonly ApiFactory _factory;

    public OrderReservationIntegrationTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Concurrent_place_order_requests_only_reserve_the_available_stock_once()
    {
        const int availableQuantity = 1;
        var catalog = await SeedCatalogAsync(availableQuantity);
        var command = CreatePlaceOrderCommand(catalog, quantity: 1);

        async Task<Result<OrderDto>> PlaceOrderAsync()
        {
            await using var scope = _factory.Services.CreateAsyncScope();
            var handler = CreatePlaceOrderHandler(scope.ServiceProvider, catalog.User);
            return await handler.Handle(command, TestContext.Current.CancellationToken);
        }

        var results = await Task.WhenAll(PlaceOrderAsync(), PlaceOrderAsync());

        results.Count(r => r.IsSuccess).Should().Be(1);
        var failure = results.Single(r => !r.IsSuccess);
        failure.ErrorCode.Should().Be(ErrorCodes.Conflict);

        await using var verifyScope = _factory.Services.CreateAsyncScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var inventory = await db.Inventories.SingleAsync(
            i => i.Id == catalog.InventoryId,
            TestContext.Current.CancellationToken);
        inventory.Quantity.Should().Be(availableQuantity);
        inventory.ReservedQuantity.Should().Be(1);

        var orders = await db.Orders
            .Include(o => o.OrderItems)
            .Where(o => o.UserId == catalog.User.Id)
            .ToListAsync(TestContext.Current.CancellationToken);
        orders.Should().ContainSingle();
        orders[0].OrderItems.Should().ContainSingle(i => i.InventoryId == catalog.InventoryId);
    }

    [Fact]
    public async Task Duplicate_completed_webhooks_confirm_stock_only_once()
    {
        const int availableQuantity = 5;
        const int orderedQuantity = 2;
        var catalog = await SeedCatalogAsync(availableQuantity);

        Guid orderId;
        decimal totalAmount;
        await using (var orderScope = _factory.Services.CreateAsyncScope())
        {
            var handler = CreatePlaceOrderHandler(orderScope.ServiceProvider, catalog.User);
            var placed = await handler.Handle(
                CreatePlaceOrderCommand(catalog, orderedQuantity),
                TestContext.Current.CancellationToken);

            placed.IsSuccess.Should().BeTrue(placed.Error);
            orderId = placed.Data!.Id;
            totalAmount = placed.Data.TotalAmount;
        }

        var amount = totalAmount.ToString("F2", CultureInfo.InvariantCulture);
        var signature = BuildSignature(orderId.ToString(), amount);
        var command = new ProcessPayHereWebhookCommand(
            MerchantId,
            orderId.ToString(),
            $"payhere-{Guid.NewGuid():N}",
            amount,
            Currency,
            2,
            signature,
            "VISA",
            "Success",
            "************1234",
            null,
            JsonSerializer.Serialize(new Dictionary<string, string>
            {
                ["merchant_id"] = MerchantId,
                ["order_id"] = orderId.ToString(),
                ["payhere_amount"] = amount,
                ["payhere_currency"] = Currency,
                ["status_code"] = "2",
            }));

        async Task<bool> ProcessWebhookAsync()
        {
            await using var scope = _factory.Services.CreateAsyncScope();
            var handler = CreateWebhookHandler(scope.ServiceProvider);
            return await handler.Handle(command, TestContext.Current.CancellationToken);
        }

        var webhookResults = await Task.WhenAll(ProcessWebhookAsync(), ProcessWebhookAsync());
        webhookResults.Should().OnlyContain(success => success);

        await using var verifyScope = _factory.Services.CreateAsyncScope();
        var db = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var order = await db.Orders
            .Include(o => o.Payments)
            .Include(o => o.OrderStatusHistory)
            .SingleAsync(o => o.Id == orderId, TestContext.Current.CancellationToken);
        order.Status.Should().Be(OrderStatus.PROCESSING);
        order.PaymentStatus.Should().Be(PaymentStatus.COMPLETED);
        order.ReservedUntil.Should().BeNull();
        order.Payments.Should().ContainSingle();
        order.Payments.Single().GatewayTransactionId.Should().Be(command.PaymentId);
        order.OrderStatusHistory.Count(h => h.Status == OrderStatus.PROCESSING).Should().Be(1);

        var inventory = await db.Inventories.SingleAsync(
            i => i.Id == catalog.InventoryId,
            TestContext.Current.CancellationToken);
        inventory.Quantity.Should().Be(availableQuantity - orderedQuantity);
        inventory.ReservedQuantity.Should().Be(0);
    }

    [Fact]
    public async Task Cleanup_cancels_expired_reservations_and_releases_stock()
    {
        const int availableQuantity = 5;
        const int orderedQuantity = 3;
        var catalog = await SeedCatalogAsync(availableQuantity);

        Guid orderId;
        await using (var seedScope = _factory.Services.CreateAsyncScope())
        {
            var db = seedScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var inventory = await db.Inventories.SingleAsync(
                i => i.Id == catalog.InventoryId,
                TestContext.Current.CancellationToken);
            inventory.ReservedQuantity = orderedQuantity;

            var now = DateTimeOffset.UtcNow;
            var order = new Order
            {
                Id = Guid.NewGuid(),
                OrderNumber = $"ORD-TEST-{Guid.NewGuid():N}",
                UserId = catalog.User.Id,
                AddressId = catalog.Address.Id,
                Status = OrderStatus.PENDING,
                PaymentStatus = PaymentStatus.PENDING,
                Subtotal = 100m,
                TotalAmount = 100m,
                ReservedUntil = now.AddMinutes(-1),
                DeliveryAddressString = "Test delivery address",
                CreatedAt = now.AddMinutes(-11),
            };

            order.OrderItems.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                InventoryId = catalog.InventoryId,
                Quantity = orderedQuantity,
                UnitPrice = 100m,
                TotalPrice = 100m,
                Sku = "SKU-EXPIRED",
                ProductName = "Expired Reservation Product",
                CategoryName = "Test",
                ColorName = "Black",
                CreatedAt = now.AddMinutes(-11),
            });

            order.Payments.Add(new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                Amount = 100m,
                Currency = Currency,
                Method = PaymentMethod.CARD,
                Status = PaymentStatus.PENDING,
                GatewayProvider = "payhere",
                CreatedAt = now.AddMinutes(-11),
            });

            order.OrderStatusHistory.Add(new OrderStatusHistory
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                Status = OrderStatus.PENDING,
                Notes = "Order placed by customer. Awaiting payment.",
                CreatedAt = now.AddMinutes(-11),
            });

            db.Orders.Add(order);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            orderId = order.Id;
        }

        var cleanup = new OrderReservationCleanupService(
            _factory.Services.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<OrderReservationCleanupService>.Instance);

        await cleanup.CleanupExpiredReservationsAsync(TestContext.Current.CancellationToken);

        await using var verifyScope = _factory.Services.CreateAsyncScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var orderAfterCleanup = await verifyDb.Orders
            .Include(o => o.Payments)
            .Include(o => o.OrderStatusHistory)
            .SingleAsync(o => o.Id == orderId, TestContext.Current.CancellationToken);
        orderAfterCleanup.Status.Should().Be(OrderStatus.CANCELLED);
        orderAfterCleanup.PaymentStatus.Should().Be(PaymentStatus.FAILED);
        orderAfterCleanup.ReservedUntil.Should().BeNull();
        orderAfterCleanup.CancelReason.Should().NotBeNullOrWhiteSpace();
        orderAfterCleanup.Payments.Should().ContainSingle(p => p.Status == PaymentStatus.FAILED);
        orderAfterCleanup.OrderStatusHistory.Should().Contain(h => h.Status == OrderStatus.CANCELLED);

        var inventoryAfterCleanup = await verifyDb.Inventories.SingleAsync(
            i => i.Id == catalog.InventoryId,
            TestContext.Current.CancellationToken);
        inventoryAfterCleanup.Quantity.Should().Be(availableQuantity);
        inventoryAfterCleanup.ReservedQuantity.Should().Be(0);
    }

    private async Task<SeededCatalog> SeedCatalogAsync(int availableQuantity)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var suffix = Guid.NewGuid().ToString("N");

        var role = new RoleBuilder().WithName($"test_role_{suffix}").Build();
        var user = new UserBuilder().WithRole(role.Id).Build();
        var address = new AddressBuilder().WithOwner(user.Id).Build();

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = $"test_category_{suffix}",
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
        };

        var product = new ProductBuilder()
            .WithCategory(category.Id)
            .WithName($"Test Product {suffix}")
            .Build();
        product.SellingPrice = 100m;
        product.DiscountPercentage = 0m;
        product.IsActive = true;

        var color = new ColorBuilder().WithName($"test_color_{suffix}").Build();
        var variant = new ProductVariantBuilder()
            .WithProduct(product)
            .WithColor(color)
            .Build();
        variant.IsActive = true;

        var inventory = new InventoryBuilder()
            .WithVariant(variant.Id)
            .WithQuantity(availableQuantity)
            .Build();

        db.Roles.Add(role);
        db.Users.Add(user);
        db.Addresses.Add(address);
        db.Categories.Add(category);
        db.Products.Add(product);
        db.Colors.Add(color);
        db.ProductVariants.Add(variant);
        db.Inventories.Add(inventory);

        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        return new SeededCatalog(user, address, inventory.Id);
    }

    private static PlaceOrderCommand CreatePlaceOrderCommand(SeededCatalog catalog, int quantity)
        => new(
            new DeliveryAddressDto { Id = catalog.Address.Id },
            [new PlaceOrderItemRequest { InventoryId = catalog.InventoryId, Quantity = quantity }]);

    private static PlaceOrderHandler CreatePlaceOrderHandler(IServiceProvider services, User user)
        => new(
            new FakeUserContext().ForUser(user),
            services.GetRequiredService<IUserRepository>(),
            services.GetRequiredService<IOrderRepository>(),
            services.GetRequiredService<IAddressRepository>(),
            services.GetRequiredService<IInventoryRepository>(),
            new OrderNumberGenerator(),
            services.GetRequiredService<IUnitOfWork>());

    private static ProcessPayHereWebhookHandler CreateWebhookHandler(IServiceProvider services)
    {
        IConfiguration configuration = TestConfiguration.Create(
            ("PayHere:MerchantId", MerchantId),
            ("PayHere:MerchantSecret", MerchantSecret));

        return new ProcessPayHereWebhookHandler(
            services.GetRequiredService<IOrderRepository>(),
            services.GetRequiredService<IPaymentRepository>(),
            services.GetRequiredService<IInventoryRepository>(),
            new PaymentService(new HashingService()),
            services.GetRequiredService<IUnitOfWork>(),
            configuration);
    }

    private static string BuildSignature(string orderId, string amount)
    {
        var hashing = new HashingService();
        var hashedSecret = hashing.GetMd5(MerchantSecret);
        return hashing.GetMd5($"{MerchantId}{orderId}{amount}{Currency}2{hashedSecret}");
    }

    private sealed record SeededCatalog(User User, Address Address, Guid InventoryId);
}
