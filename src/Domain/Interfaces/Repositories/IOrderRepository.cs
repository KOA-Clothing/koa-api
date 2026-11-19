using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<Order?> FindByIdAsync(Guid orderId, CancellationToken ct = default);
        Task<Order?> FindByOrderNumberAsync(string orderNumber, CancellationToken ct = default);
        Task AddAsync(Order order, CancellationToken ct = default);
        Task UpdateAsync(Order order, CancellationToken ct = default);
    }
}
