using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class EmailVerificationConfiguration : IEntityTypeConfiguration<EmailVerification>
    {
        public void Configure(EntityTypeBuilder<EmailVerification> builder)
        {
            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.TokenHash)
                   .IsUnique()
                   .HasDatabaseName("ix_email_verifications_token_hash");

            builder.HasIndex(x => new { x.UserId, x.VerifiedAt, x.ExpiresAt })
                   .HasDatabaseName("ix_email_verifications_user_id_verified_expires");
        }
    }
}
