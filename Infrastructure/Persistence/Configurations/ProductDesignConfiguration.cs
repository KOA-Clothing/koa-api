using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class ProductDesignConfiguration : IEntityTypeConfiguration<ProductDesign>
    {
        public void Configure(EntityTypeBuilder<ProductDesign> builder)
        {
            // Composite Unique Constraint
            builder.HasIndex(pd => new { pd.ProductId, pd.DesignId })
                   .IsUnique()
                   .HasDatabaseName("idx_product_designs_product_id_design_id");

            // Index for Soft Deletes
            builder.HasIndex(pd => pd.DeletedAt)
                   .HasDatabaseName("idx_product_designs_deleted_at");

            // Relationship Configurations with Cascade Delete
            builder.HasOne(pd => pd.Product)
                   .WithMany(p => p.ProductDesigns)
                   .HasForeignKey(pd => pd.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pd => pd.Design)
                   .WithMany(d => d.ProductDesigns)
                   .HasForeignKey(pd => pd.DesignId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
