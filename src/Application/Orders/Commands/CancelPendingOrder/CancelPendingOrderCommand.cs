using Domain.Behaviors;
using MediatR;

namespace Application.Orders.Commands.CancelPendingOrder
{
    /// <summary>
    /// Cancels a customer's own pending order (e.g. after PayHere redirects to
    /// cancel_url) and immediately releases its reserved stock.
    /// </summary>
    public record CancelPendingOrderCommand(Guid OrderId) : IRequest<Result<bool>>;
}
