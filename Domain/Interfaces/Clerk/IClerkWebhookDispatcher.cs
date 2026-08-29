using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Clerk
{
    public interface IClerkWebhookDispatcher
    {
        IClerkWebhookEvent? ParseEvent(string payload);
    }
}
