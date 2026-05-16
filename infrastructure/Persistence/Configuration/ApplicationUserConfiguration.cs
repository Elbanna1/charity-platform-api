using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Configuration
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(u => u.FullName)
                            .IsRequired()
                            .HasMaxLength(150);

            builder.Property(u => u.Role)
                .IsRequired();

            builder.Property(u => u.Status)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(u => u.RefreshToken)
                .HasMaxLength(256);
        }
    }
}
