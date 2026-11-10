using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasIndex(p => p.OrderId)
                   .HasDatabaseName("ix_payments_order_id");

            builder.HasIndex(p => p.GatewayTransactionId)
                   .IsUnique()
                   .HasDatabaseName("ux_payments_gateway_transaction_id");

            // Precision for financial columns
            builder.Property(p => p.Amount).HasColumnType("decimal(10, 2)");

            builder.HasOne(p => p.Order)
                   .WithMany(o => o.Payments)
                   .HasForeignKey(p => p.OrderId)
                   .OnDelete(DeleteBehavior.Restrict); // Don't cascade delete payments if an order is deleted for audit compliance
        }
    }
}
