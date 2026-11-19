using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public PaymentRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Payment?> AddAsync(Payment payment, CancellationToken ct = default)
        {
            payment.CreatedAt = DateTimeOffset.UtcNow;

            var payment_record = await _dbContext.Payments.AddAsync(payment, ct);
            await _dbContext.SaveChangesAsync(ct);

            return payment_record.Entity;
        }

        public async Task<Payment?> FindByGatewayTransactionIdAsync(string gatewayTransactionId, CancellationToken ct = default)
        {
            return await _dbContext.Payments.FirstOrDefaultAsync(p => p.GatewayTransactionId == gatewayTransactionId, ct);
        }

        public async Task<Payment?> FindByIdAsync(Guid paymentId, CancellationToken ct = default)
        {
            return await _dbContext.Payments.FirstOrDefaultAsync(p => p.Id == paymentId, ct);
        }

        public async Task<Payment?> UpdateAsync(Payment payment, CancellationToken ct = default)
        {
            payment.UpdatedAt = DateTimeOffset.UtcNow;
            _dbContext.Payments.Update(payment);
            await _dbContext.SaveChangesAsync(ct);
            return payment;
        }
    }
}
