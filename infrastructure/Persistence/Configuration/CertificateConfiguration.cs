using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
    {
        public void Configure(EntityTypeBuilder<Certificate> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(200);

            builder.HasOne(x => x.Volunteer)
                   .WithMany()
                   .HasForeignKey(x => x.VolunteerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Opportunity)
                   .WithMany()
                   .HasForeignKey(x => x.OpportunityId)
                   .OnDelete(DeleteBehavior.SetNull);
            // ClientSetNull/SetNull because OpportunityId is now nullable; deleting
            // the opportunity must not cascade-delete admin-granted certificates.
        }
    }
}