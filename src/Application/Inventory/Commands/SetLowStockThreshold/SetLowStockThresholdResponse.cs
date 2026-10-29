using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Inventory.Commands.SetLowStockThreshold
{
    public class SetLowStockThresholdResponse
    {
        public Guid InventoryId { get; set; }
        public Guid VariantId { get; set; }
        public int LowStockThreshold { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
