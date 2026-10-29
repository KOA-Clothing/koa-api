using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Inventory.Commands.AddInventory
{
    public class AddInventoryResponse
    {
        public Guid InventoryId { get; set; }
        public Guid VariantId { get; set; }
        public int Quantity { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
