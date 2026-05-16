using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class AppreciationMessageConfiguration : IEntityTypeConfiguration<AppreciationMessage>
    {
        public void Configure(EntityTypeBuilder<AppreciationMessage> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.BeneficiaryId).IsRequired();
            builder.Property(x => x.Content).IsRequired().HasMaxLength(1000);
        }
    }
}