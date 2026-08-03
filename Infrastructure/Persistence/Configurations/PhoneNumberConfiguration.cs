using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    internal class PhoneNumberConfiguration : IEntityTypeConfiguration<PhoneNumber>
    {
        public void Configure(EntityTypeBuilder<PhoneNumber> builder)
        {
            builder.HasIndex(pn => pn.UserId)
                   .HasDatabaseName("idx_phone_numbers_user_id");

            builder.HasIndex(pn => pn.PhoneNo)
                   .HasDatabaseName("idx_phone_numbers_phone_number");

            builder.HasOne(pn => pn.User)
                   .WithMany(u => u.PhoneNumbers)
                   .HasForeignKey(pn => pn.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
