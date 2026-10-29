using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PhoneNumberRepository : IPhoneNumberRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public PhoneNumberRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PhoneNumber?> GetByIdAsync(Guid phoneNumberId, CancellationToken ct = default)
        {
            return await _dbContext.PhoneNumbers
                .FirstOrDefaultAsync(p => p.Id == phoneNumberId && p.DeletedAt == null, ct);
        }

        public async Task<List<PhoneNumber>> GetAllAsync(Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.PhoneNumbers
                .Where(p => p.UserId == userId && p.DeletedAt == null)
                .ToListAsync(ct);
        }

        public async Task<PhoneNumber?> AddAsync(PhoneNumber newNumber, CancellationToken ct = default)
        {
            var entry = await _dbContext.PhoneNumbers.AddAsync(newNumber, ct);
            await _dbContext.SaveChangesAsync(ct);
            return entry.Entity;
        }

        public async Task<PhoneNumber?> ChangeDefaultAsync(Guid userId, Guid newDefaultPhoneNumberId, CancellationToken ct = default)
        {
            var now = DateTimeOffset.UtcNow;

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);

            // Claim the target first. If it does not belong to this user (or is
            // soft-deleted), leave the existing default untouched.
            var rowsAffected = await _dbContext.PhoneNumbers
                .Where(p => p.UserId == userId && p.Id == newDefaultPhoneNumberId && p.DeletedAt == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.IsDefault, true)
                    .SetProperty(p => p.UpdatedAt, now),
                    ct);

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync(ct);
                return null;
            }

            await _dbContext.PhoneNumbers
                .Where(p => p.UserId == userId
                    && p.Id != newDefaultPhoneNumberId
                    && p.DeletedAt == null
                    && p.IsDefault)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.IsDefault, false)
                    .SetProperty(p => p.UpdatedAt, now),
                    ct);

            await transaction.CommitAsync(ct);

            return await _dbContext.PhoneNumbers
                .FirstOrDefaultAsync(p => p.Id == newDefaultPhoneNumberId && p.DeletedAt == null, ct);
        }

        public async Task<PhoneNumber?> DeleteAsync(Guid phoneNumberId, CancellationToken ct = default)
        {
            var phoneNumber = await _dbContext.PhoneNumbers
                .FirstOrDefaultAsync(p => p.Id == phoneNumberId && p.DeletedAt == null, ct);

            if (phoneNumber == null)
            {
                return null;
            }

            var now = DateTimeOffset.UtcNow;

            await _dbContext.PhoneNumbers
                .Where(p => p.Id == phoneNumberId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.DeletedAt, now)
                    .SetProperty(p => p.UpdatedAt, now),
                    ct);

            phoneNumber.DeletedAt = now;
            phoneNumber.UpdatedAt = now;

            return phoneNumber;
        }

        public async Task<int> GetCountAsync(Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.PhoneNumbers
                .CountAsync(p => p.UserId == userId && p.DeletedAt == null, ct);
        }

        public async Task<PhoneNumber?> GetDefaultAsync(Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.PhoneNumbers
                .FirstOrDefaultAsync(p => p.UserId == userId && p.IsDefault && p.DeletedAt == null, ct);
        }

        public async Task<PhoneNumber?> UpdateAsync(PhoneNumber updated, CancellationToken ct = default)
        {
            updated.UpdatedAt = DateTimeOffset.UtcNow;

            _dbContext.PhoneNumbers.Update(updated);
            await _dbContext.SaveChangesAsync(ct);

            return updated;
        }
    }
}
