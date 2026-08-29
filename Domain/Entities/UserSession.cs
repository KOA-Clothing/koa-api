using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("user_sessions")]
    public class UserSession
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Key]
        [Column("clerk__session_id")]
        public string ClerkSessionId { get; set; } = string.Empty;

        [Key]
        [Column("clerk_user_id")]
        public string ClerkUserId { get; set; } = string.Empty;

        [Required]
        [Column("clerk_client_id")]
        public string ClerkClientId { get; set; } = string.Empty;

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("status")]
        public SessionStatus Status { get; set; }

        // session  metadata
        [Column("ip_address")]
        [MaxLength(45)]
        public string? IpAddress { get; set; }

        [Column("browser_name")]
        [MaxLength(100)]
        public string? BrowserName { get; set; }

        [Column("browser_version")]
        [MaxLength(50)]
        public string? BrowserVersion { get; set; }

        [Column("device_type")]
        [MaxLength(50)]
        public string? DeviceType { get; set; }

        [Column("city")]
        [MaxLength(100)]
        public string? City { get; set; }

        [Column("country")]
        [MaxLength(100)]
        public string? Country { get; set; }

        [Column("is_mobile")]
        public bool IsMobile { get; set; }

        // timestamps
        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; }

        [Column("expires_at")]
        public DateTimeOffset ExpiresAt { get; set; }

        [Column("abondoned_at")]
        public DateTimeOffset? AbandonedAt { get; set; }

        [Column("updated_at")]
        public DateTimeOffset? UpdatedAt { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = null!;

    }
}
