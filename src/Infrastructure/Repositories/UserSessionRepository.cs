using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class UserSessionRepository : IUserSessionRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public UserSessionRepository(
            ApplicationDbContext dbContext
            )
        {
            _dbContext = dbContext;
        }

        public async Task<UserSession?> AddAdsync(UserSession userSession, CancellationToken ct = default)
        {
            var session = await _dbContext.UserSessions.AddAsync(userSession, ct);
            await _dbContext.SaveChangesAsync(ct);
            return session.Entity;
        }

        public async Task<UserSession?> GetByClerkSessionId(string clerkSessionId, CancellationToken ct = default)
        {
            return await _dbContext.UserSessions
                .FirstOrDefaultAsync(s => s.ClerkSessionId == clerkSessionId, ct);
        }

        public async Task<UserSession?> DeleteAsync(UserSession userSession, CancellationToken ct = default)
        {
            _dbContext.UserSessions.Remove(userSession);
            await _dbContext.SaveChangesAsync(ct);
            return userSession;
        }

        public async Task<UserSession?> UpdateAsync(UserSession userSession, CancellationToken ct = default)
        {
            _dbContext.UserSessions.Update(userSession);
            await _dbContext.SaveChangesAsync(ct);
            return userSession;
        }
    }
}
