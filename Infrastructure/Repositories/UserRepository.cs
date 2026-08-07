using Domain.Entities;
using Domain.Interfaces.Repositories;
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
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync(ct);
            return user;
        }
    }
}
