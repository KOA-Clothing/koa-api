using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Clerk
{
    public interface IClerkWebhookEvent : INotification
    {
        string Type { get; }
    }
}
