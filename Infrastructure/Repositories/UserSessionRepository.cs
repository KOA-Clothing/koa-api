using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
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
            return session.Entity;
        }
    }
}
