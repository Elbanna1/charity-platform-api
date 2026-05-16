using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class TransparencyReportConfiguration : IEntityTypeConfiguration<TransparencyReport>
    {
        public void Configure(EntityTypeBuilder<TransparencyReport> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
            builder.Property(x => x.FileUrl).IsRequired();
            builder.Property(x => x.Period).HasMaxLength(50);
            builder.Property(x => x.TotalSpent).HasColumnType("decimal(18,2)");

        }
    }
}