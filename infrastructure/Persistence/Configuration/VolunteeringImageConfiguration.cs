using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class VolunteeringImageConfiguration : IEntityTypeConfiguration<VolunteeringImage>
    {
        public void Configure(EntityTypeBuilder<VolunteeringImage> builder)
        {
            builder.HasKey(vi => vi.Id);

            builder.Property(vi => vi.ImageUrl)
                   .IsRequired()
                   .HasMaxLength(1000);

            builder.HasOne(vi => vi.VolunteeringOpportunity)
                   .WithMany(vo => vo.GalleryImages)
                   .HasForeignKey(vi => vi.VolunteeringOpportunityId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
