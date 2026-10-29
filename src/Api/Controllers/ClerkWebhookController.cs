using Domain.Interfaces.Clerk;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Svix;
using System.Net;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/webhooks/clerk")]
    public class ClerkWebhookController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ClerkWebhookController> _logger;
        private readonly IClerkWebhookDispatcher _dispatcher;
        private readonly IServiceScopeFactory _scopeFactory;

        public ClerkWebhookController(
            IConfiguration configuration,
            ILogger<ClerkWebhookController> logger,
            IClerkWebhookDispatcher dispatcher,
            IServiceScopeFactory scopeFactory)
        {
            _configuration = configuration;
            _logger = logger;
            _dispatcher = dispatcher;
            _scopeFactory = scopeFactory;
        }

        [HttpPost]
        public async Task<IActionResult> HandleWebhook()
        {
            var secret = _configuration["Clerk:WebhookSecret"];
            if (string.IsNullOrEmpty(secret))
            {
                return StatusCode(500, "Webhook secret not configured.");
            }

            // 1. Read the raw request body
            using var reader = new StreamReader(Request.Body);
            var payload = await reader.ReadToEndAsync();

            // 2. Extract Svix headers
            var headers = new WebHeaderCollection();
            foreach (var header in Request.Headers)
            {
                headers.Add(header.Key, header.Value.ToString());
            }

            // 3. Verify Signature
            try
            {
                var webhook = new Webhook(secret);
                webhook.Verify(payload, headers);
            }
            catch (Svix.Exceptions.WebhookVerificationException)
            {
                return BadRequest("Invalid signature.");
            }

            // 4. Dispatcher converts payload to strongly-typed event
            var clerkEvent = _dispatcher.ParseEvent(payload);
            if (clerkEvent == null)
            {
                return Ok(); // Unhandled event types
            }

            // 5. Fire-and-forget to MediatR to ensure immediate 200 OK
            _ = Task.Run(async () =>
            {
                using var scope = _scopeFactory.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                try
                {
                    // Publish routes it to INotificationHandler<ClerkWebhookEvent<ClerkUserPayload>>
                    await mediator.Publish(clerkEvent);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error handling webhook event {Type}", clerkEvent.Type);
                }
            });

            return Ok();
        }
    }
}
