using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class VolunteeringOpportunityConfiguration : IEntityTypeConfiguration<VolunteeringOpportunity>
    {
        public void Configure(EntityTypeBuilder<VolunteeringOpportunity> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(o => o.Description)
                   .IsRequired();

            builder.Property(o => o.Location)
                   .IsRequired()
                   .HasMaxLength(500);

            // ولو حابب تحدد نوع البيانات لعدد المتطوعين (اختياري)
            builder.Property(o => o.RequiredVolunteers)
                   .IsRequired();

            builder.Property(o => o.CoverImageUrl)
                   .HasMaxLength(1000);

        }
    }
}