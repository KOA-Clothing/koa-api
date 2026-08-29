using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IUserSessionRepository
    {
        Task<UserSession?> GetByClerkSessionId(string clerkSessionId, CancellationToken ct = default);
        Task<UserSession?> AddAdsync(UserSession userSession, CancellationToken ct = default);
        Task<UserSession?> UpdateAsync(UserSession userSession, CancellationToken ct = default);
        Task<UserSession?> DeleteAsync(UserSession userSession, CancellationToken ct = default);
    }
}
