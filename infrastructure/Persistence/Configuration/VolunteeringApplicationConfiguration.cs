using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class VolunteeringApplicationConfiguration : IEntityTypeConfiguration<VolunteeringApplication>
{
    public void Configure(EntityTypeBuilder<VolunteeringApplication> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasOne(a => a.Opportunity)
               .WithMany(o => o.Applications)
               .HasForeignKey(a => a.OpportunityId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Volunteer)
               .WithMany()
               .HasForeignKey(a => a.VolunteerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}