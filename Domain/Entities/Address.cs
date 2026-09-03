using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    [Table("addresses")]
    public class Address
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
        public string Label { get; set; }

        [Required]
        [StringLength(20)]
        [Column("house_no")]
        public string HouseNo { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("address_line1")]
        public string AddressLine1 { get; set; } = string.Empty;

        [StringLength(255)]
        [Column("address_line2")]
        public string? AddressLine2 { get; set; }

        [Required]
        [StringLength(100)]
        [Column("city")]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("province")]
        public string Province { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Column("zipcode")]
        public string Zipcode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("country")]
        public string Country { get; set; } = "Sri Lanka";

        [Column("type")]
        public AddressType Type { get; set; } = AddressType.DELIVERY;

        [Column("is_default")]
        public bool IsDefault { get; set; } = false;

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
