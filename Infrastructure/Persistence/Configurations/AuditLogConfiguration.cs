using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.HasIndex(a => a.UserId)
                   .HasDatabaseName("idx_audit_logs_user_id");

            builder.HasIndex(a => a.EntityId)
                   .HasDatabaseName("idx_audit_logs_entity_id");

            builder.HasIndex(a => a.CreatedAt)
                   .HasDatabaseName("idx_audit_logs_created_at");
        }
    }
}