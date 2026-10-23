using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class ProductCollectionConfiguration : IEntityTypeConfiguration<ProductCollection>
    {
        public void Configure(EntityTypeBuilder<ProductCollection> builder)
        {
            builder.HasIndex(pc => new { pc.ProductId, pc.CollectionId })
                   .IsUnique();

            builder.HasIndex(pc => pc.CollectionId);

            builder.HasOne(pc => pc.Product)
                   .WithMany()
                   .HasForeignKey(pc => pc.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pc => pc.Collection)
                   .WithMany(c => c.ProductCollections)
                   .HasForeignKey(pc => pc.CollectionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
