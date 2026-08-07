using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IEmailVerificationRepository
    {
        public Task<EmailVerification?> AddAsync(EmailVerification emailVerification, CancellationToken ct = default);
        public Task<EmailVerification?> GetByTokenAsync(string tokenHash, CancellationToken ct = default);
        public Task<EmailVerification?> UpdateAsync(EmailVerification emailVerification, CancellationToken ct = default);
    }
}
