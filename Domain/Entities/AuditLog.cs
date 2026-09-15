using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("audit_logs")]
    public class AuditLog
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Column("user_id")]
        public Guid? UserId { get; set; }

        [Column("clerk_user_id")]
        public string? ClerkUserId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("action")]
        public string Action { get; set; } = string.Empty;

        [Column("entity_id")]
        public Guid? EntityId { get; set; }

        [Column("values", TypeName = "jsonb")]
        public string? Values { get; set; }

        [StringLength(500)]
        [Column("description")]
        public string? Description { get; set; }

        [StringLength(45)]
        [Column("ip_address")]
        public string? IpAddress { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        // Navigation Property
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;
    }
}
