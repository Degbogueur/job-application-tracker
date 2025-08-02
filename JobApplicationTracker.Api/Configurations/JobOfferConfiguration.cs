using JobApplicationTracker.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplicationTracker.Api.Configurations;

public class JobOfferConfiguration : IEntityTypeConfiguration<JobOffer>
{
    public void Configure(EntityTypeBuilder<JobOffer> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Title).IsRequired().HasMaxLength(100);
        builder.Property(o => o.Source).HasConversion<string>().HasMaxLength(50);
        builder.Property(o => o.Url).IsRequired().HasMaxLength(500);
        builder.Property(a => a.DatePosted).HasColumnType("date");
        builder.Property(a => a.ApplicationDeadline).HasColumnType("date");
        builder.Property(o => o.SalaryMin).HasPrecision(10, 2);
        builder.Property(o => o.SalaryMax).HasPrecision(10, 2);

        builder.HasIndex(o => o.Title);
        builder.HasIndex(o => o.Url);

        builder.HasMany(o => o.Applications)
               .WithOne(a => a.JobOffer)
               .HasForeignKey(a => a.JobOfferId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
