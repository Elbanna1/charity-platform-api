using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class VolunteerChallengeConfiguration : IEntityTypeConfiguration<VolunteerChallenge>
    {
        public void Configure(EntityTypeBuilder<VolunteerChallenge> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Volunteer)
                   .WithMany()
                   .HasForeignKey(x => x.VolunteerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Challenge)
                   .WithMany(c => c.VolunteerChallenges)
                   .HasForeignKey(x => x.ChallengeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}