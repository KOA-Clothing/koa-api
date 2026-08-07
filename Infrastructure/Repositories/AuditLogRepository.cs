using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public AuditLogRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(AuditLog auditLog, CancellationToken ct)
        {
            await _dbContext.AuditLogs.AddAsync(auditLog, ct);
            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
