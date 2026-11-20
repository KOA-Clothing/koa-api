using Api.Extensions;
using Application.Design.Commands.Create;
using Application.Orders.Commands.CancelPendingOrder;
using Application.Orders.Commands.PlaceOrder;
using Application.Orders.Queries.GetOrderById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/orders")]
    //[Authorize(Roles = "customer")]
    public class OrderController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }

        /// <summary>
        /// Returns one of the signed-in customer's own orders. The storefront
        /// payment-status page polls this after PayHere closes its modal.
        /// </summary>
        [HttpGet("{orderId:guid}")]
        public async Task<IActionResult> GetOrderById(Guid orderId, CancellationToken ct)
        {
            var query = new GetOrderByIdQuery(orderId);
            var result = await _mediator.Send(query, ct);
            return result.ToActionResult();
        }

        /// <summary>
        /// Cancels a pending order and releases its reserved stock immediately.
        /// Called when PayHere redirects the customer back to cancel_url.
        /// </summary>
        [HttpPost("{orderId:guid}/cancel")]
        public async Task<IActionResult> CancelPendingOrder(Guid orderId, CancellationToken ct)
        {
            var command = new CancelPendingOrderCommand(orderId);
            var result = await _mediator.Send(command, ct);
            return result.ToActionResult();
        }
    }
}
