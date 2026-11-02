using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("phone_numbers")]
    public class PhoneNumber
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("label")]
        public required string Label { get; set; }

        [Required]
        [StringLength(20)]
        [Column("phone_number")]
        public required string PhoneNo { get; set; }

        [StringLength(4)]
        [Column("country_code")]
        public string? CountryCode { get; set; } = "+94";

        [Column("type")]
        public PhoneNumberType Type { get; set; } = PhoneNumberType.MOBILE;

        [Column("is_default")]
        public bool IsDefault { get; set; } = false;

        [Column("is_verified")]
        public bool IsVerified { get; set; } = false;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("updated_at")]
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        // Soft-delete
        [Column("deleted_at")]
        public DateTimeOffset? DeletedAt { get; set; }

        // Foreign Key
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;
    }
}
