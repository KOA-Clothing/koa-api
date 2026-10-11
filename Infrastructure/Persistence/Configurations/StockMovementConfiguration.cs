using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
    {
        public void Configure(EntityTypeBuilder<StockMovement> builder)
        {
            builder.HasIndex(sm => sm.InventoryId)
                   .HasDatabaseName("ix_stock_movements_inventory_id");

            builder.HasOne(sm => sm.Inventory)
                   .WithMany() // e.g., .WithMany(i => i.StockMovements) if the collection exists
                   .HasForeignKey(sm => sm.InventoryId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(sm => sm.CreatedByUser)
                   .WithMany()
                   .HasForeignKey(sm => sm.CreatedBy)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
