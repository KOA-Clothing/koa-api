using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IUserContext
    {
        Guid GetUserId();
        string GetClerkUserId();
        string GetUserEmail();
        string GetClientIp();
    }
}
