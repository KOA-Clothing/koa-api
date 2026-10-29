using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class AddressRepository : IAddressRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public AddressRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Address?> AddAsync(Address address, CancellationToken ct = default)
        {
            var newAddress = await _dbContext.Addresses.AddAsync(address, ct);
            await _dbContext.SaveChangesAsync();
            return newAddress.Entity;
        }

        public async Task<List<Address>> GetAllAsync(Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.Addresses
                .Where(a => a.UserId == userId && a.DeletedAt == null)
                .ToListAsync(ct);
        }

        public async Task<Address?> GetByIdAsync(Guid addressId, CancellationToken ct = default)
        {
            return await _dbContext.Addresses.FirstOrDefaultAsync(a => a.Id == addressId && a.DeletedAt == null);
        }

        public async Task<int> GetCountAsync(Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.Addresses.Where(a => a.UserId == userId && a.DeletedAt == null).CountAsync(ct);
        }

        public async Task<Address?> GetDefaultAsync(Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.Addresses.FirstOrDefaultAsync(a => a.UserId == userId && a.IsDefault == true && a.DeletedAt == null);
        }

        public async Task<Address?> ChangeDefaultAsync(Guid userId, Guid newDefaultAddressId, CancellationToken ct = default)
        {
            var now = DateTimeOffset.UtcNow;

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);

            // Claim the target first. If it does not belong to this user (or is
            // soft-deleted), leave the existing default untouched.
            var rowsAffected = await _dbContext.Addresses
                .Where(a => a.UserId == userId && a.Id == newDefaultAddressId && a.DeletedAt == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.IsDefault, true)
                    .SetProperty(a => a.UpdatedAt, now),
                    ct);

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync(ct);
                return null;
            }

            await _dbContext.Addresses
                .Where(a => a.UserId == userId
                    && a.Id != newDefaultAddressId
                    && a.DeletedAt == null
                    && a.IsDefault)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.IsDefault, false)
                    .SetProperty(a => a.UpdatedAt, now),
                    ct);

            await transaction.CommitAsync(ct);

            return await _dbContext.Addresses
                .FirstOrDefaultAsync(a => a.Id == newDefaultAddressId && a.DeletedAt == null, ct);
        }

        public async Task<Address?> DeleteAsync(Guid addressId, CancellationToken ct = default)
        {
            var address = await _dbContext.Addresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.DeletedAt == null, ct);

            if (address == null)
            {
                return null;
            }

            var now = DateTimeOffset.UtcNow;

            await _dbContext.Addresses
                .Where(a => a.Id == addressId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.DeletedAt, now)
                    .SetProperty(a => a.UpdatedAt, now),
                    ct);

            address.DeletedAt = now;
            address.UpdatedAt = now;

            return address;
        }

        public async Task<Address?> UpdateAsync(Address updated, CancellationToken ct = default)
        {
            updated.UpdatedAt = DateTimeOffset.UtcNow;

            _dbContext.Addresses.Update(updated);
            await _dbContext.SaveChangesAsync(ct);

            return updated;
        }
    }
}
