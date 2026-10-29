using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IPhoneNumberRepository
    {
        Task<List<PhoneNumber?>> GetAllAsync(Guid userId, CancellationToken ct = default);
        Task<PhoneNumber?> GetByIdAsync(Guid addressId, CancellationToken ct = default);
        Task<PhoneNumber?> AddAsync(PhoneNumber newNumber, CancellationToken ct = default);
        Task<int> GetCountAsync(Guid userId, CancellationToken ct = default);
        Task<PhoneNumber?> GetDefaultAsync(Guid userId, CancellationToken ct = default);
        Task<PhoneNumber?> ChangeDefaultAsync(Guid userId, Guid newDefaultAddressId, CancellationToken ct = default);
        Task<PhoneNumber?> DeleteAsync(Guid AddressId, CancellationToken ct = default);
        Task<PhoneNumber?> UpdateAsync(PhoneNumber updated, CancellationToken ct = default);
    }
}
