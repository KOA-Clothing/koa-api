using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IUserContext
    {
        public Guid GetUserId();
        string GetUserEmail();
        public string GetClientIp();
    }
}
