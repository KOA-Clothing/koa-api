using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasIndex(r => r.Name)
                   .IsUnique()
                   .HasFilter("deleted_at IS NULL");

            builder.HasIndex(r => r.DeletedAt)
                   .HasDatabaseName("idx_roles_deleted_at");

            builder.Property(r => r.Permissions)
                   .HasColumnType("jsonb");
        }
    }
}
