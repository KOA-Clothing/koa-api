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
    [IgnoreAntiforgeryToken]
    [Route("api/webhooks/payhere")]
    public class PayHereWebhookController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PayHereWebhookController> _logger;

        public PayHereWebhookController(
            IMediator mediator, 
            ILogger<PayHereWebhookController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> HandleWebhook(CancellationToken ct)
        {
            var form = await Request.ReadFormAsync(ct);
            var formDict = form.ToDictionary(k => k.Key, v => v.Value.ToString());
            var rawPayload = JsonSerializer.Serialize(formDict);

            _logger.LogInformation("PayHere webhook received: {Payload}", rawPayload);

            var merchantId = form["merchant_id"].ToString();
            var orderId = form["order_id"].ToString();
            var paymentId = form["payment_id"].ToString();
            var payhereAmount = form["payhere_amount"].ToString();
            var payhereCurrency = form["payhere_currency"].ToString();
            var md5Sig = form["md5sig"].ToString();

            if (!int.TryParse(form["status_code"].ToString(), out var statusCode))
            {
                _logger.LogWarning("PayHere webhook missing or invalid status_code: {Payload}", rawPayload);
                return BadRequest("Invalid status_code.");
            }

            var command = new ProcessPayHereWebhookCommand(
                merchantId,
                orderId,
                paymentId,
                payhereAmount,
                payhereCurrency,
                statusCode,
                md5Sig,
                NullIfEmpty(form["method"].ToString()),
                NullIfEmpty(form["status_message"].ToString()),
                NullIfEmpty(form["card_no"].ToString()),
                NullIfEmpty(form["customer_token"].ToString()),
                rawPayload
            );

            var success = await _mediator.Send(command, ct);

            if (!success)
            {
                _logger.LogWarning("PayHere webhook rejected for OrderId {OrderId}", orderId);
                return BadRequest("Invalid signature or missing order.");
            }

            return Ok();
        }

        private static string? NullIfEmpty(string value) =>
            string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
