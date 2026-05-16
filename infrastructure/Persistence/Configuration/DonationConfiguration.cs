using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class DonationConfiguration : IEntityTypeConfiguration<Donation>
    {
        public void Configure(EntityTypeBuilder<Donation> builder)
        {
            builder.Property(d => d.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(d => d.TransactionId)
                .HasMaxLength(250);

            // Status is part of two composite indexes — keep it bounded so it
            // remains indexable (nvarchar(max) cannot be an index key column).
            builder.Property(d => d.Status)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasOne(d => d.Campaign)
                .WithMany(c => c.Donations)
                .HasForeignKey(d => d.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(d => d.Donor)
                .WithMany()
                .HasForeignKey(d => d.DonorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}