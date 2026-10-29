
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace TestSupport.Fakes;

/// <summary>
/// Captures audit-log writes so tests can assert on action, entity and payload.
/// </summary>
public sealed class FakeAuditLogRepository : IAuditLogRepository
{
    public List<AuditLog> Logs { get; } = [];

    public Task AddAsync(AuditLog auditLog, CancellationToken ct = default)
    {
        Logs.Add(auditLog);
        return Task.CompletedTask;
    }
}
