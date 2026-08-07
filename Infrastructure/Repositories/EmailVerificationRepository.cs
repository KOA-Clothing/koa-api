using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class EmailVerificationRepository : IEmailVerificationRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public EmailVerificationRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<EmailVerification?> AddAsync(EmailVerification emailVerification, CancellationToken ct = default)
        {
            var newToken = await _dbContext.EmailVerifications.AddAsync(emailVerification);
            return newToken.Entity;
        }

        public async Task<EmailVerification?> GetByTokenAsync(string tokenHash, CancellationToken ct = default)
        {
            var tokenRecord = await _dbContext.EmailVerifications
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);
            return tokenRecord;
        }

        public async Task<EmailVerification?> UpdateAsync(EmailVerification emailVerification, CancellationToken ct = default)
        {
            var updated = _dbContext.EmailVerifications.Update(emailVerification);
            await _dbContext.SaveChangesAsync(ct);
            return updated.Entity;
        }
    }
}
