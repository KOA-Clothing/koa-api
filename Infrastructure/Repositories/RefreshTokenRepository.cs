using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        public readonly ApplicationDbContext _dbContext;

        public RefreshTokenRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<RefreshToken?> AddAsync(RefreshToken refreshToken, CancellationToken ct)
        {
            var newRefreshToken = await _dbContext.RefreshTokens.AddAsync(refreshToken, ct);
            await _dbContext.SaveChangesAsync(ct);
            return newRefreshToken.Entity;
        }

        public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken ct)
        {
            return await _dbContext.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, ct);
        }

        public async Task<RefreshToken?> UpdateAsync(RefreshToken refreshToken, CancellationToken ct = default)
        {
            var updated = _dbContext.RefreshTokens.Update(refreshToken);
            await _dbContext.SaveChangesAsync(ct);
            return updated.Entity;
        }
    }
}
