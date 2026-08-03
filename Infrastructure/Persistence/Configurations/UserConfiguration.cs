using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasIndex(u => u.Email)
                   .IsUnique()
                   .HasFilter("deleted_at IS NULL");

            builder.HasIndex(u => u.RoleId)
                   .HasDatabaseName("idx_users_role_id");

            builder.HasIndex(u => u.DeletedAt)
                   .HasDatabaseName("idx_users_deleted_at");
        }
    }
}
