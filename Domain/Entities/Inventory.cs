using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("inventory")]
    public class Inventory
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [Column("variant_id")]
        public Guid VariantId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; } = 0;

        [Column("reserved_quantity")]
        public int ReservedQuantity { get; set; } = 0;

        [Column("low_stock_threshold")]
        public int? LowStockThreshold { get; set; } = 5;

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("updated_at")]
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("deleted_at")]
        public DateTimeOffset? DeletedAt { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(VariantId))]
        public ProductVariant Variant { get; set; } = null!;
    }
}
