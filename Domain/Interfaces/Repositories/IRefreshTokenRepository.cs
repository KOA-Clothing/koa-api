using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> AddAsync(RefreshToken refreshToken, CancellationToken ct = default);
        Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken ct = default);
        Task<RefreshToken?> UpdateAsync(RefreshToken refreshToken, CancellationToken ct = default);
    }
}
