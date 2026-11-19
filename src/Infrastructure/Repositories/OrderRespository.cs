using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class OrderRespository : IOrderRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public OrderRespository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Order order, CancellationToken ct = default)
        {
            await _dbContext.Orders.AddAsync(order, ct);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<Order?> FindByIdAsync(Guid orderId, CancellationToken ct = default)
        {
            return await _dbContext.Orders
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.Id == orderId, ct);
        }

        public async Task<Order?> FindByIdWithDetailsAsync(Guid orderId, CancellationToken ct = default)
        {
            return await _dbContext.Orders
                .Include(o => o.Payments)
                .Include(o => o.OrderItems)
                .Include(o => o.OrderStatusHistory)
                .FirstOrDefaultAsync(o => o.Id == orderId, ct);
        }

        public async Task LockOrderAsync(Guid orderId, CancellationToken ct = default)
        {
            // The aggregate forces the whole subquery to execute, acquiring a
            // row lock that is held until the ambient transaction ends.
            await _dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT COUNT(*) FROM (SELECT id FROM orders WHERE id = {orderId} FOR UPDATE) AS locked_order",
                ct);
        }

        public async Task<IReadOnlyList<Guid>> GetExpiredPendingReservationIdsAsync(
            DateTimeOffset now,
            int batchSize,
            CancellationToken ct = default)
        {
            return await _dbContext.Orders
                .Where(o => o.Status == OrderStatus.PENDING
                            && o.ReservedUntil != null
                            && o.ReservedUntil <= now)
                .OrderBy(o => o.ReservedUntil)
                .Take(batchSize)
                .Select(o => o.Id)
                .ToListAsync(ct);
        }

        public async Task<Order?> FindByOrderNumberAsync(string orderNumber, CancellationToken ct = default)
        {
            return await _dbContext.Orders
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber, ct);
        }

        public async Task AddStatusHistoryAsync(OrderStatusHistory history, CancellationToken ct = default)
        {
            await _dbContext.OrderStatusHistory.AddAsync(history, ct);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Order order, CancellationToken ct = default)
        {
            _dbContext.Orders.Update(order);
            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
