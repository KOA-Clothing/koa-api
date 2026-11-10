using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("order_status_history")]
    public class OrderStatusHistory
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [Column("order_id")]
        public Guid OrderId { get; set; }

        [Column("status")]
        public OrderStatus Status { get; set; }

        [StringLength(500)]
        [Column("notes")]
        public string? Notes { get; set; }

        [Column("created_by")]
        public Guid CreatedBy { get; set; }

        [Column("created_by_clerk_id")]
        public string? CreatedByClerkId { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        // Navigation Properties
        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = null!;
    }
}
