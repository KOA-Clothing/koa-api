using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IPaymentRepository
    {
        Task<Payment?> AddAsync(Payment payment, CancellationToken ct = default);
        Task<Payment?> FindByIdAsync(Guid paymentId, CancellationToken ct = default);
        Task<Payment?> FindByGatewayTransactionIdAsync(string gatewayTransactionId, CancellationToken ct = default);
        Task<Payment?> UpdateAsync(Payment payment, CancellationToken ct = default);
    }
}
