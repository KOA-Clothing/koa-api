using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IUserContext
    {
        public Guid GetUserId();
        public string GetClientIp();
    }
}
