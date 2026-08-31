using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IClerkSyncService
    {
        Task UpdateUserRoleAsync(string clerkId, string roleName, CancellationToken ct = default);
    }
}
