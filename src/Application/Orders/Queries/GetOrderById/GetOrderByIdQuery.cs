using Domain.Behaviors;
using Domain.Models;
using MediatR;

namespace Application.Orders.Queries.GetOrderById
{
    /// <summary>
    /// Loads one of the signed-in customer's own orders. Used by the storefront
    /// payment-status page to poll until PayHere's webhook settles the order.
    /// </summary>
    public record GetOrderByIdQuery(Guid OrderId) : IRequest<Result<OrderDto>>;
}
