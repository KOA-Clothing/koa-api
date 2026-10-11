using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Inventory.Commands.AddInventory
{
    public record AddInventoryCommand(
        Guid InventoryId,
        int Quantity
    ) : IRequest<Result<AddInventoryResponse>>;
}
