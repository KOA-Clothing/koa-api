using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Orders.Commands.PlaceOrder
{
    public class PlaceOrderItemRequest
    {
        public Guid InventoryId { get; set; }
        public int Quantity { get; set; }
    }
}
