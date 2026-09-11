using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {
            builder.HasIndex(i => i.VariantId)
                   .IsUnique()
                   .HasDatabaseName("ux_inventory_variant_id");

            builder.HasOne(i => i.Variant)
                   .WithOne(v => v.Inventory)
                   .HasForeignKey<Inventory>(i => i.VariantId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
