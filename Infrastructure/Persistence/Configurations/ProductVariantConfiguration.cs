using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.HasIndex(v => v.Sku)
                   .IsUnique()
                   .HasDatabaseName("ux_product_variants_sku");

            builder.HasIndex(v => new { v.ProductId, v.ColorId, v.Size })
                   .IsUnique()
                   .HasDatabaseName("ux_product_variants_product_color_size");

            builder.HasOne(v => v.Product)
                   .WithMany(p => p.Variants)
                   .HasForeignKey(v => v.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(v => v.Color)
                   .WithMany(c => c.Variants)
                   .HasForeignKey(v => v.ColorId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
