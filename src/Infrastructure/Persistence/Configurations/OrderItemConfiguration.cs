using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasIndex(oi => oi.OrderId)
                   .HasDatabaseName("ix_order_items_order_id");

            // Precision for decimals
            builder.Property(oi => oi.UnitPrice).HasColumnType("decimal(10, 2)");
            builder.Property(oi => oi.DiscountAmount).HasColumnType("decimal(10, 2)");
            builder.Property(oi => oi.TotalPrice).HasColumnType("decimal(10, 2)");

            // Relationships
            builder.HasOne(oi => oi.Order)
                   .WithMany(o => o.OrderItems)
                   .HasForeignKey(oi => oi.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(oi => oi.Inventory)
                   .WithMany() // Assuming no reverse navigation from Inventory to OrderItems needed
                   .HasForeignKey(oi => oi.InventoryId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
