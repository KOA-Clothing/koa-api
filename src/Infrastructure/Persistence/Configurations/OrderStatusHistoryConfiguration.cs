using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
    {
        public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
        {
            builder.HasIndex(osh => osh.OrderId)
                   .HasDatabaseName("ix_order_status_history_order_id");

            builder.HasOne(osh => osh.Order)
                   .WithMany(o => o.OrderStatusHistory)
                   .HasForeignKey(osh => osh.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
