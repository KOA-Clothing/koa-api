using Application.Inventory.Commands.AddInventory;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using TestSupport.Builders;
using TestSupport.Fakes;

namespace Koa.Tests.Inventories;

public class AddInventoryHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IInventoryRepository> _inventory = new();
    private readonly FakeAuditLogRepository _audit = new();
    private readonly AddInventoryHandler _handler;

    public AddInventoryHandlerTests()
    {
        _handler = new AddInventoryHandler(_userContext, _inventory.Object, _audit);
    }

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await _handler.Handle(new AddInventoryCommand(Guid.NewGuid(), 5), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _inventory.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Missing_inventory_returns_not_found()
    {
        _inventory.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Inventory?)null);

        var result = await _handler.Handle(new AddInventoryCommand(Guid.NewGuid(), 5), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.NotFound);
        _inventory.Verify(x => x.UpdateAsync(It.IsAny<Inventory>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Quantity_is_added_and_change_is_audited()
    {
        var current = new InventoryBuilder().WithQuantity(5).Build();
        _inventory.Setup(x => x.GetByIdAsync(current.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(current);
        _inventory.Setup(x => x.UpdateAsync(It.IsAny<Inventory>(), It.IsAny<CancellationToken>()))
            .Returns((Inventory inventory, CancellationToken _) => Task.FromResult<Inventory?>(inventory));
        var movement = new StockMovement
        {
            Id = Guid.NewGuid(),
            InventoryId = current.Id,
            MovementType = Domain.Enums.StockMovementType.IN,
            QuantityChanged = 3,
            CreatedByClerkId = _userContext.ClerkUserId,
        };
        _inventory.Setup(x => x.AddStockMovementRecordAsync(It.IsAny<StockMovement>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(movement);

        var result = await _handler.Handle(new AddInventoryCommand(current.Id, 3), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Quantity.Should().Be(8);
        result.Data.InventoryId.Should().Be(current.Id);

        _inventory.Verify(x => x.AddStockMovementRecordAsync(
            It.Is<StockMovement>(m =>
                m.InventoryId == current.Id &&
                m.MovementType == Domain.Enums.StockMovementType.IN &&
                m.QuantityChanged == 3 &&
                m.CreatedByClerkId == _userContext.ClerkUserId),
            It.IsAny<CancellationToken>()), Times.Once);

        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.InventoryIncreased);
        _audit.Logs[0].Values.Should().Contain(movement.Id.ToString());
    }

    [Fact]
    public async Task Failed_update_returns_operation_failed_without_audit_log()
    {
        var current = new InventoryBuilder().WithQuantity(5).Build();
        _inventory.Setup(x => x.GetByIdAsync(current.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(current);
        _inventory.Setup(x => x.UpdateAsync(It.IsAny<Inventory>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Inventory?)null);

        var result = await _handler.Handle(new AddInventoryCommand(current.Id, 3), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.OperationFailed);
        _inventory.Verify(x => x.AddStockMovementRecordAsync(It.IsAny<StockMovement>(), It.IsAny<CancellationToken>()), Times.Never);
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task Failed_stock_movement_returns_operation_failed_instead_of_throwing()
    {
        var current = new InventoryBuilder().WithQuantity(5).Build();
        _inventory.Setup(x => x.GetByIdAsync(current.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(current);
        _inventory.Setup(x => x.UpdateAsync(It.IsAny<Inventory>(), It.IsAny<CancellationToken>()))
            .Returns((Inventory inventory, CancellationToken _) => Task.FromResult<Inventory?>(inventory));
        _inventory.Setup(x => x.AddStockMovementRecordAsync(It.IsAny<StockMovement>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StockMovement?)null);

        var result = await _handler.Handle(new AddInventoryCommand(current.Id, 3), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.OperationFailed);
        _audit.Logs.Should().BeEmpty();
    }
}
