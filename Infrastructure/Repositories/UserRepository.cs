using Domain.Entities;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Domain.Models.ClerkEvents.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> AddAsync(User user, CancellationToken ct = default)
        {
            var newUser = await _dbContext.Users.AddAsync(user, ct);
            await _dbContext.SaveChangesAsync(ct);
            return newUser.Entity;
        }

        public async Task<bool> IsEmailExistAsync(string email, CancellationToken ct = default)
        {
            return await _dbContext.Users.AnyAsync(u => u.Email == email, ct);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            return await _dbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email, ct);
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _dbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public async Task<User?> UpdateAsync(User user, CancellationToken ct = default)
        {
            user.UpdatedAt = DateTimeOffset.UtcNow;

            var entry = _dbContext.Entry(user);
            if (entry.State == EntityState.Detached)
            {
                _dbContext.Users.Update(user);
            }

            // Newly linked external accounts (not yet persisted) must be inserted, not updated.
            // EF Core treats an untracked child discovered in a tracked graph with a non-default
            // Guid key as an existing row, so SaveChanges would emit an UPDATE and fail with a
            // DbUpdateConcurrencyException. Explicitly mark new ones as Added.
            var existingIds = new HashSet<Guid>(await _dbContext.UserExternalAccounts
                .Where(e => e.UserId == user.Id)
                .Select(e => e.Id)
                .ToListAsync(ct));

            foreach (var externalAccount in user.ExternalAccounts)
            {
                if (!existingIds.Contains(externalAccount.Id))
                {
                    _dbContext.Entry(externalAccount).State = EntityState.Added;
                }
            }

            await _dbContext.SaveChangesAsync(ct);
            return user;
        }

        public async Task<User?> GetByClerkUserIdAsync(string ClerkId, CancellationToken ct = default)
        {
            return await _dbContext.Users
                .Include(u => u.Role)
                .Include(u => u.ExternalAccounts)
                .FirstOrDefaultAsync(u => u.ClerkId == ClerkId, ct);
        }

        public async Task<User?> DeleteAsync(User user, CancellationToken ct = default)
        {
            user.DeletedAt = DateTimeOffset.UtcNow;
            user.IsActive = false;

            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync(ct);
            return user;
        }

        public async Task<UserProfileDto?> GetProfileAsync(string clerkUserId, CancellationToken ct = default)
        {
            var trimmedClerkId = clerkUserId?.Trim();

            if (string.IsNullOrEmpty(trimmedClerkId))
            {
                return null;
            }

            return await _dbContext.Users
                .AsNoTracking()
                .AsSplitQuery() // Prevents Cartesian explosion and INNER JOIN row elimination
                .Where(u => u.ClerkId == trimmedClerkId && u.DeletedAt == null)
                .Select(u => new UserProfileDto
                {
                    Id = u.Id,
                    Email = u.Email,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    PasswordEnabled = u.PasswordEnabled,
                    ProfileImageUrl = u.ProfileImageUrl ?? string.Empty,
                    Addresses = u.Addresses
                        .Where(a => a.DeletedAt == null)
                        .Select(a => new AddressDto
                        {
                            Id = a.Id,
                            Label = a.Label,
                            HouseNo = a.HouseNo,
                            AddressLine1 = a.AddressLine1,
                            AddressLine2 = a.AddressLine2,
                            City = a.City,
                            Province = a.Province,
                            Zipcode = a.Zipcode,
                            Country = a.Country,
                            Type = a.Type,
                            IsDefault = a.IsDefault,
                            CreatedAt = a.CreatedAt, // Fixed: mapped to a.CreatedAt
                            UpdatedAt = a.UpdatedAt
                        }).ToList(),
                    PhoneNumbers = u.PhoneNumbers
                        .Where(p => p.DeletedAt == null)
                        .Select(p => new PhoneNumberDto
                        {
                            Id = p.Id,
                            Label = p.Label,
                            PhoneNumber = p.PhoneNo,
                            CountryCode = p.CountryCode,
                            Type = p.Type,
                            IsDefault = p.IsDefault,
                            IsVerified = p.IsVerified,
                            IsActive = p.IsActive,
                            CreatedAt = p.CreatedAt,
                            UpdatedAt = p.UpdatedAt
                        }).ToList(),
                    ExternalAccounts = u.ExternalAccounts.Select(ea => new ExternalAccountDto
                    {
                        Provider = ea.Provider,
                        ProviderUserId = ea.ProviderUserId,
                        EmailAddress = ea.EmailAddress,
                    }).ToList()
                })
                .FirstOrDefaultAsync(ct);
        }
    }
}
