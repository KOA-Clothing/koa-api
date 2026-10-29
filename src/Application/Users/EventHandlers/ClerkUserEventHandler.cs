using Application.Users.Events.CreateUser;
using Application.Users.Events.DeleteUser;
using Application.Users.Events.UpdateUser;
using Domain.Models.ClerkEvents;
using Domain.Models.ClerkEvents.Users;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Users.EventHandlers
{
    public class ClerkUserEventHandler : INotificationHandler<ClerkWebhookEvent<ClerkUserPayload>>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ClerkUserEventHandler> _logger;

        public ClerkUserEventHandler(IMediator mediator, ILogger<ClerkUserEventHandler> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public async Task Handle(ClerkWebhookEvent<ClerkUserPayload> notification, CancellationToken cancellationToken)
        {
            var data = notification.Data;
            var email = data.EmailAddresses.FirstOrDefault()?.EmailAddress ?? string.Empty;

            // Map Clerk external accounts
            var externalAccounts = data.ExternalAccounts?.Select(ea => new ExternalAccountDto
            {
                Provider = ea.Provider,
                ProviderUserId = ea.ProviderUserId,
                EmailAddress = ea.EmailAddress
            }).ToList() ?? new List<ExternalAccountDto>();

            switch (notification.Type)
            {
                case "user.created":
                    await _mediator.Send(new CreateUserCommand(data.Id, email, data.FirstName ?? "", data.LastName ?? "", data.ProfileImageUrl ?? "", data.PasswordEnabled, externalAccounts), cancellationToken);
                    break;

                case "user.updated":
                    await _mediator.Send(new UpdateUserCommand(data.Id, email, data.FirstName ?? "", data.LastName ?? "", data.ProfileImageUrl ?? "", data.PasswordEnabled, externalAccounts), cancellationToken);
                    break;

                case "user.deleted":
                    await _mediator.Send(new DeleteUserCommand(data.Id), cancellationToken);
                    break;

                default:
                    _logger.LogWarning("Unhandled user event type: {Type}", notification.Type);
                    break;
            }
        }
    }
}
