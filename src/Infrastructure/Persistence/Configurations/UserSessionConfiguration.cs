using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
    {
        public void Configure(EntityTypeBuilder<UserSession> builder)
        {
            builder.ToTable("user_sessions");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Status)
                   .HasConversion<string>()
                   .HasColumnName("status");

            // Foreign Key & Navigation Configuration
            builder.HasOne(s => s.User)
                   .WithMany()
                   .HasForeignKey(s => s.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Indexes for Query Optimization
            builder.HasIndex(s => s.UserId)
                   .HasDatabaseName("idx_user_sessions_user_id");

            builder.HasIndex(s => s.ClerkClientId)
                   .HasDatabaseName("idx_user_sessions_client_id");

            builder.HasIndex(s => s.Status)
                   .HasDatabaseName("idx_user_sessions_status");

            builder.HasIndex(s => s.ExpiresAt)
                   .HasDatabaseName("idx_user_sessions_expires_at");
        }
    }
}