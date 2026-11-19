using Domain.Entities;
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

        public async Task<Order?> FindByOrderNumberAsync(string orderNumber, CancellationToken ct = default)
        {
            return await _dbContext.Orders
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber, ct);
        }

        public async Task UpdateAsync(Order order, CancellationToken ct = default)
        {
            _dbContext.Orders.Update(order);
            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
