using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("email_verifications")]
    public class EmailVerification
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.Empty;

        [Column("user_id")]
        public Guid UserId { get; set; } = Guid.Empty;

        [Column("token_hash")]
        public string TokenHash { get; set; } = string.Empty;

        [Column("expires_at")]
        public DateTimeOffset ExpiresAt { get; set; }

        [Column("verified_at")]
        public DateTimeOffset? VerifiedAt { get; set; }

        [Column("created_at")]
        public DateTimeOffset? CreatedAt { get; set; }

        //Foreign Key
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;
    }
}
