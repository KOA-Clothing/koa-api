using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.HasIndex(pi => new { pi.ProductId, pi.ColorId })
                   .HasDatabaseName("ix_product_images_product_color");

            builder.HasIndex(pi => new { pi.ProductId, pi.ColorId, pi.IsPrimary })
                   .IsUnique()
                   .HasDatabaseName("ux_product_images_primary_per_color")
                   .HasFilter("\"is_primary\" = true");

            builder.HasOne(pi => pi.Product)
                   .WithMany(p => p.ProductImages)
                   .HasForeignKey(pi => pi.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pi => pi.Color)
                   .WithMany(c => c.ProductImages)
                   .HasForeignKey(pi => pi.ColorId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
