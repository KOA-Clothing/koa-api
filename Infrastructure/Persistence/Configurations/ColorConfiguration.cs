using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class ColorConfiguration : IEntityTypeConfiguration<Color>
    {
        public void Configure(EntityTypeBuilder<Color> builder)
        {
            builder.HasIndex(c => c.Name)
                   .IsUnique()
                   .HasFilter("deleted_at IS NULL")
                   .HasDatabaseName("idx_colors_name_unique");

            builder.HasIndex(c => c.DeletedAt)
                   .HasDatabaseName("idx_colors_deleted_at");

            builder.Property(c => c.HexCode)
                   .HasColumnType("char(6)");
        }
    }
}
