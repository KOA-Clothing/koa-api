using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("user_external_accounts")]
    public class UserExternalAccount
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("provider")]
        public SsoProvider Provider { get; set; } // e.g., "oauth_google"

        [Required]
        [StringLength(255)]
        [Column("provider_user_id")]
        public string ProviderUserId { get; set; } = string.Empty; // ID provided by the SSO provider

        [StringLength(255)]
        [Column("email_address")]
        public string? EmailAddress { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("updated_at")]
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        // Navigation Property
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;
    }
}
