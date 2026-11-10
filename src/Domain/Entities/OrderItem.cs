using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("order_items")]
    public class OrderItem
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [Column("order_id")]
        public Guid OrderId { get; set; }

        [Column("inventory_id")]
        public Guid? InventoryId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("unit_price")]
        public decimal UnitPrice { get; set; }

        [Column("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column("total_price")]
        public decimal TotalPrice { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        // Loose relational IDs for historical tracing (no strict FK constraints)
        [Column("variant_id")]
        public Guid? VariantId { get; set; }

        [Column("product_id")]
        public Guid? ProductId { get; set; }

        // Snapshot Fields
        [Required]
        [StringLength(100)]
        [Column("sku")]
        public string Sku { get; set; } = null!;

        [Required]
        [StringLength(200)]
        [Column("product_name")]
        public string ProductName { get; set; } = null!;

        [Required]
        [StringLength(100)]
        [Column("category_name")]
        public string CategoryName { get; set; } = "Uncategorized";

        [Required]
        [StringLength(10)]
        [Column("size_name")]
        public ClothingSize Size { get; set; } = ClothingSize.M;

        [Required]
        [StringLength(100)]
        [Column("color_name")]
        public string ColorName { get; set; } = null!;

        [StringLength(6)]
        [Column("color_hex_code", TypeName = "char(6)")]
        public string? ColorHexCode { get; set; }

        [StringLength(500)]
        [Column("swatch_image_url")]
        public string? SwatchImageUrl { get; set; }

        [StringLength(500)]
        [Column("primary_image_url")]
        public string? PrimaryImageUrl { get; set; }

        [Column("gender")]
        public Gender Gender { get; set; } = Gender.Unisex;

        [Column("age_group")]
        public AgeGroup AgeGroup { get; set; } = AgeGroup.Adult;

        // Navigation Properties
        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = null!;

        [ForeignKey(nameof(InventoryId))]
        public Inventory? Inventory { get; set; }
    }
}
