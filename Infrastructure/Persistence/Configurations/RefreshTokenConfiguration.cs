using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class RefreshTokenConfiguration
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasIndex(rt => rt.TokenHash)
                .HasDatabaseName("ix_refresh_tokens_token_hash");

            builder.HasIndex(rt => rt.UserId)
                .HasDatabaseName("ix_refresh_tokens_user_id");

            builder.HasIndex(rt => rt.ExpiresAt)
                   .HasDatabaseName("ix_refresh_tokens_expires_at");
        }
    }
}
