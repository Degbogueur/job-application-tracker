using JobApplicationTracker.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplicationTracker.Api.Configurations;

public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(EntityTypeBuilder<JobApplication> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasIndex(a => a.CurrentStatus);
        builder.HasIndex(a => new { a.UserId, a.JobOfferId }).IsUnique();

        builder.Property(a => a.ApplicationDate).IsRequired().HasColumnType("date");
        builder.Property(a => a.CurrentStatus).HasConversion<string>().HasMaxLength(50);
        builder.Property(a => a.RejectionReason).HasConversion<string>().HasMaxLength(50);
        builder.Property(a => a.ExpectedSalaryMin).HasPrecision(10, 2);
        builder.Property(a => a.ExpectedSalaryMax).HasPrecision(10, 2);

        builder.HasMany(a => a.StatusHistory)
               .WithOne(h => h.JobApplication)
               .HasForeignKey(h => h.JobApplicationId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
