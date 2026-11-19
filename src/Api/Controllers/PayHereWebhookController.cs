using Application.Payments.Commands.ProcessPayHereWebhook;
using Domain.Models.Payments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Api.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/webhooks/payhere")]
    public class PayHereWebhookController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PayHereWebhookController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> HandleWebhook([FromForm] PayHereNotifyRequest request)
        {
            // Serialize the form data for debugging before passing to Application layer
            var rawPayload = JsonSerializer.Serialize(Request.Form.ToDictionary(x => x.Key, x => x.Value.ToString()));

            var command = new ProcessPayHereWebhookCommand(
                request.MerchantId,
                request.OrderId,
                request.PaymentId,
                request.PayhereAmount,
                request.PayhereCurrency,
                request.StatusCode,
                request.Md5Sig,
                request.Method,
                request.StatusMessage,
                request.CardNo,
                request.CustomerToken,
                rawPayload
            );

            // Await the task. PayHere expects a 200 OK only after successful validation and storage.
            var success = await _mediator.Send(command);

            if (!success)
            {
                return BadRequest("Invalid signature or missing order.");
            }

            return Ok();
        }
    }
}
