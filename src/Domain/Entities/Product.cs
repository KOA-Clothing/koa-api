using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("products")]
    public class Product
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(200)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("description", TypeName = "text")]
        public string? Description { get; set; }

        [Required]
        [Column("category_id")]
        public Guid CategoryId { get; set; }

        [StringLength(500)]
        [Column("size_guide")]
        public string? SizeGuide { get; set; }

        [Column("cost_price", TypeName = "numeric(10,2)")]
        public decimal CostPrice { get; set; }

        [Column("selling_price", TypeName = "numeric(10,2)")]
        public decimal SellingPrice { get; set; }

        [Column("gender")]
        public Gender Gender { get; set; } = Gender.Unisex;

        [Column("age_group")]
        public AgeGroup AgeGroup { get; set; } = AgeGroup.Adult;

        [StringLength(100)]
        [Column("material")]
        public string? Material { get; set; }

        [Column("care_instructions", TypeName = "text")]
        public string? CareInstructions { get; set; }

        [Column("discount_percentage", TypeName = "numeric(5,2)")]
        public decimal DiscountPercentage { get; set; }

        [Column("is_featured")]
        public bool IsFeatured { get; set; } = false;

        [Column("is_active")]
        public bool IsActive { get; set; } = false;

        [Column("status")]
        public ProductStatus Status { get; set; } = ProductStatus.Draft;

        [StringLength(150)]
        [Column("meta_title")]
        public string? MetaTitle { get; set; }

        [StringLength(300)]
        [Column("meta_description")]
        public string? MetaDescription { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("updated_at")]
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("deleted_at")]
        public DateTimeOffset? DeletedAt { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;
        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
        public ICollection<ProductDesign> ProductDesigns { get; set; } = new List<ProductDesign>();
        public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
    }
}
