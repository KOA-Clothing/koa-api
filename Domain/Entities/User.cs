using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    [Table("users")]
    public class User
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        [Column("clerk_id")]
        public string ClerkId { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("email")]
        public string Email { get; set; } = string.Empty;

        //[Required]
        //[StringLength(255)]
        //[Column("password_hash")]
        //public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("last_name")]
        public string LastName { get; set; } = string.Empty;

        [StringLength(2048)]
        [Column("profile_image_url")]
        public string? ProfileImageUrl { get; set; }

        [Required]
        [Column("role_id")]
        public Guid RoleId { get; set; }

        [Column("password_enabled")]
        public bool PasswordEnabled { get; set; } = false;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("updated_at")]
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        // Soft-delete
        [Column("deleted_at")]
        public DateTimeOffset? DeletedAt { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(RoleId))]
        public Role Role { get; set; } = null!;

        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

        public ICollection<Address> Addresses { get; set; } = new List<Address>();

        public ICollection<PhoneNumber> PhoneNumbers { get; set; } = new List<PhoneNumber>();

        public ICollection<UserExternalAccount> ExternalAccounts { get; set; } = new List<UserExternalAccount>();
    }
}
