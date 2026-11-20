using Domain.Entities;
using Domain.Models;

namespace Application.Orders
{
    /// <summary>
    /// Single mapping from the order aggregate to its API contract, shared by
    /// place-order and order-by-id so both endpoints return the same shape.
    /// </summary>
    internal static class OrderDtoMapper
    {
        public static OrderDto ToDto(Order order, Domain.Entities.Address address)
        {
            return new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                UserId = order.UserId,
                Status = order.Status,
                PaymentStatus = order.PaymentStatus,
                Subtotal = order.Subtotal,
                DiscountAmount = order.DiscountAmount,
                ShippingFee = order.ShippingFee,
                TaxAmount = order.TaxAmount,
                TotalAmount = order.TotalAmount,
                Notes = order.Notes,
                CancelReason = order.CancelReason,
                CreatedAt = order.CreatedAt,
                DeliveryAddress = new AddressDto
                {
                    Id = address.Id,
                    Label = address.Label,
                    HouseNo = address.HouseNo,
                    AddressLine1 = address.AddressLine1,
                    AddressLine2 = address.AddressLine2,
                    City = address.City,
                    Province = address.Province,
                    Zipcode = address.Zipcode,
                    Country = address.Country
                },
                OrderItems = order.OrderItems.Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    InventoryId = item.InventoryId ?? Guid.Empty,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    DiscountAmount = item.DiscountAmount,
                    TotalPrice = item.TotalPrice,
                    CreatedAt = item.CreatedAt
                }).ToList()
            };
        }
    }
}
