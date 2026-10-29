using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Filters
{
    public class InventoryFilter
    {
        public Guid? ProductId { get; init; }
        public Guid? VariantId { get; init; }
        public Guid? ColorId { get; init; }
        public ClothingSize? Size { get; init; }
    }
}
