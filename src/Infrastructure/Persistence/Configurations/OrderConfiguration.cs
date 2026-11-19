using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasIndex(o => o.OrderNumber)
                   .IsUnique()
                   .HasDatabaseName("ux_orders_order_number");

            builder.HasIndex(o => o.UserId)
                   .HasDatabaseName("ix_orders_user_id");

            builder.HasIndex(o => o.Status)
                   .HasDatabaseName("ix_orders_status");

            builder.HasIndex(o => o.PaymentStatus)
                   .HasDatabaseName("ix_orders_payment_status");

            // Partial index backing the reservation-cleanup query. Only PENDING
            // reservations with an expiry need to be scanned by the worker.
            builder.HasIndex(o => o.ReservedUntil)
                   .HasDatabaseName("ix_orders_reserved_until_pending")
                   .HasFilter("\"status\" = 1");

            builder.HasOne(o => o.DeliveryAddress)
                   .WithMany() // No navigation property needed on the Address side
                   .HasForeignKey(o => o.AddressId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("fk_orders_addresses_address_id");

            // Precision for decimals
            builder.Property(o => o.Subtotal).HasColumnType("decimal(10, 2)");
            builder.Property(o => o.DiscountAmount).HasColumnType("decimal(10, 2)");
            builder.Property(o => o.ShippingFee).HasColumnType("decimal(10, 2)");
            builder.Property(o => o.TaxAmount).HasColumnType("decimal(10, 2)");
            builder.Property(o => o.TotalAmount).HasColumnType("decimal(10, 2)");
        }
    }
}
