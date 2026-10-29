using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("stock_movements")]
    public class StockMovement
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [Column("inventory_id")]
        public Guid InventoryId { get; set; }

        [Required]
        [Column("movement_type")]
        public StockMovementType MovementType { get; set; }

        [Column("quantity_changed")]
        public int QuantityChanged { get; set; } = 0;

        [Column("reason")]
        [MaxLength(500)]
        public string? Reason { get; set; }

        [Column("reference_id")]
        public Guid? ReferenceId { get; set; }

        [Column("notes", TypeName = "text")]
        public string? Notes { get; set; }

        [Column("created_by")]
        public Guid? CreatedBy { get; set; }

        [Column("created_by_clerk_id")]
        public string? CreatedByClerkId { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        
        // Navigation Properties
        [ForeignKey(nameof(InventoryId))]
        public Inventory Inventory { get; set; } = null!;

        [ForeignKey(nameof(CreatedBy))]
        public User? CreatedByUser { get; set; }
    }
}
