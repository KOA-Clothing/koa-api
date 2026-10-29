using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class UserExternalAccountConfiguration : IEntityTypeConfiguration<UserExternalAccount>
    {
        public void Configure(EntityTypeBuilder<UserExternalAccount> builder)
        {
            builder.ToTable("user_external_accounts");

            builder.HasKey(e => e.Id);

            // 1. Enum to String Conversion
            builder.Property(e => e.Provider)
                   .HasConversion<string>()
                   .HasColumnName("provider");

            // 2. Foreign Key Configuration
            builder.HasOne(e => e.User)
                   .WithMany(u => u.ExternalAccounts) // Maps to the collection in User entity
                   .HasForeignKey(e => e.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // 3. Unique Index: An external ID (e.g., specific Google account) can only be linked once globally
            builder.HasIndex(e => e.ProviderUserId)
                   .IsUnique()
                   .HasDatabaseName("uidx_user_ext_provider_user_id");

            // 4. Unique Index: A user can only have one connection per provider type
            builder.HasIndex(e => new { e.UserId, e.Provider })
                   .IsUnique()
                   .HasDatabaseName("uidx_user_ext_user_id_provider");
        }
    }
}
