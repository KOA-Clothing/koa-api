using Domain.Enums;
using Domain.Models.ClerkEvents.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; }
        public Guid UserId { get; set; }
        public AddressDto DeliveryAddress { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = new();
        public string? Notes { get; set; }
        public string? CancelReason { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
