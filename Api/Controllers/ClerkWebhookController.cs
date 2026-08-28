using Api.Extensions;
using Application.Users.Commands.CreateUser;
using Application.Users.Commands.DeleteUser;
using Application.Users.Commands.UpdateUser;
using Domain.Behaviors;
using Domain.Models;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Svix;
using Svix.Models;
using System.Net;
using System.Text.Json;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/webhooks/clerk")]
    public class ClerkWebhookController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ClerkWebhookController> _logger;

        public ClerkWebhookController(
            IMediator mediator, 
            IConfiguration configuration,
            ILogger<ClerkWebhookController> logger
            )
        {
            _mediator = mediator;
            _configuration = configuration;
            _logger = logger;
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

            // 4. Parse payload and dispatch command
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var clerkEvent = JsonSerializer.Deserialize<ClerkWebhookEvent>(payload, options);

            if (clerkEvent?.Data == null)
            {
                return Ok();
            }

            switch (clerkEvent?.Type)
            {
                case "user.created":
                    var CreateEmail = clerkEvent.Data.EmailAddresses.FirstOrDefault()?.EmailAddress ?? string.Empty;
                    var CreateResult = await _mediator.Send(new CreateUserCommand(
                        clerkEvent.Data.Id,
                        CreateEmail,
                        clerkEvent.Data.FirstName,
                        clerkEvent.Data.LastName
                    ));
                    //CreateResult.ToActionResult();
                    break;

                case "user.updated":
                    var UpdateEmail = clerkEvent.Data.EmailAddresses.FirstOrDefault()?.EmailAddress ?? string.Empty;
                    var UpdateResult = await _mediator.Send(new UpdateUserCommand(
                        clerkEvent.Data.Id,
                        UpdateEmail,
                        clerkEvent.Data.FirstName,
                        clerkEvent.Data.LastName
                    ));
                    //UpdateResult.ToActionResult();
                    break;

                case "user.deleted":
                    var DeleteResult = await _mediator.Send(new DeleteUserCommand(clerkEvent.Data.Id));
                    //DeleteResult.ToActionResult();
                    break;

                default:
                    _logger.LogInformation($"Clerk webhook request {clerkEvent?.Type} left unhanlded.");
                    break;
            }

            return Ok();
        }
    }
}
