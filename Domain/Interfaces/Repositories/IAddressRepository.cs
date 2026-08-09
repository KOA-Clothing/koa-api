using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IAddressRepository
    {
        Task<List<Address?>> GetAllAsync(Guid userId, CancellationToken ct = default);
        Task<Address?> GetByIdAsync(Guid addressId, CancellationToken ct = default);
        Task<Address?> AddAsync(Address address, CancellationToken ct = default);
        Task<int> GetCountAsync(Guid userId, CancellationToken ct = default);
        Task<Address?> GetDefaultAsync(Guid userId, CancellationToken ct = default);
        Task<Address?> ChangeDefaultAsync(Guid userId, Guid newDefaultAddressId, CancellationToken ct = default);
        Task<Address?> DeleteAsync(Guid AddressId, CancellationToken ct = default);
        Task<Address?> UpdateAsync(Address updated, CancellationToken ct = default);
    }
}
