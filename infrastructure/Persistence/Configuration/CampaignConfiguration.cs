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
    public class CampaignConfiguration: IEntityTypeConfiguration<Campaign>
    {
        public void Configure(EntityTypeBuilder<Campaign> builder)
        {
            builder.Property(c => c.Title)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(c => c.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.GoalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(c => c.RaisedAmount)
                .HasColumnType("decimal(18,2)");

           

        }
    }
}
