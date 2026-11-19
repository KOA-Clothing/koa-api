using Amazon.Runtime.Internal;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Orders.Commands.PlaceOrder
{
    public record PlaceOrderCommand(
        DeliveryAddressDto DeliveryAddress,
        List<PlaceOrderItemRequest> Items,
        string? Notes = null
        ) : IRequest<Result<OrderDto>>;
}
