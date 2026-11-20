using Api.Extensions;
using Application.Payments.Queries.GetCheckoutHash;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/payments")]
    //[Authorize(Roles = "customer")]
    public class PaymentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PaymentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("checkout-hash/{orderId:guid}")]
        public async Task<IActionResult> GetCheckoutHash([FromRoute] Guid orderId, CancellationToken ct)
        {
            var query = new GetCheckoutHashQuery(orderId);
            var response = await _mediator.Send(query, ct);
            return response.ToActionResult();
        }
    }
}
