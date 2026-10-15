using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Inventory.Commands.SetLowStockThreshold
{
    public record SetLowStockThresholdCommand(
        Guid InventoryId,
        int LowStockThreshold
    ) : IRequest<Result<SetLowStockThresholdResponse>>;
}
