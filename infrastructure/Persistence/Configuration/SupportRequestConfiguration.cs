using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class SupportRequestConfiguration : IEntityTypeConfiguration<SupportRequest>
    {
        public void Configure(EntityTypeBuilder<SupportRequest> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.BeneficiaryId).IsRequired();
            builder.Property(x => x.RequestType).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Status).IsRequired().HasMaxLength(50);
            builder.Property(x => x.UrgencyLevel).HasMaxLength(50);
            builder.Property(x => x.RequestedAmount).HasColumnType("decimal(18,2)");

            builder.HasOne(x => x.Beneficiary)
                .WithMany()
                .HasForeignKey(x => x.BeneficiaryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Documents)
                .WithOne(x => x.SupportRequest)
                .HasForeignKey(x => x.SupportRequestId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class SupportRequestDocumentConfiguration : IEntityTypeConfiguration<SupportRequestDocument>
    {
        public void Configure(EntityTypeBuilder<SupportRequestDocument> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FileUrl).IsRequired();
            builder.Property(x => x.FileType).HasMaxLength(50);
            builder.Property(x => x.DocumentType).HasMaxLength(100);
        }
    }
}