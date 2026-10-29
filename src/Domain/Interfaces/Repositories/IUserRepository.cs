using Domain.Entities;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<bool> IsEmailExistAsync(string email, CancellationToken ct = default);
        Task<User?> AddAsync(User user, CancellationToken ct = default);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<User?> GetByClerkUserIdAsync(string ClerkId, CancellationToken ct = default);
        Task<User?> UpdateAsync(User user, CancellationToken ct = default);
        Task<User?> DeleteAsync(User user, CancellationToken ct = default);


        //
        Task<UserProfileDto?> GetProfileAsync(string clerkUserId, CancellationToken ct = default);
    }
}
