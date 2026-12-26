using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class RecommendationRunConfiguration : IEntityTypeConfiguration<RecommendationRun>
    {
        public void Configure(EntityTypeBuilder<RecommendationRun> builder)
        {
            builder.ToTable("RecommendationRuns", t =>
            {
                t.HasCheckConstraint(
                    "CK_RecommendationRuns_Status",
                    "[Status] IN (N'Completed', N'Failed')");
            });

            builder.HasKey(rr => rr.Id);

            builder.Property(rr => rr.AlgorithmVersion)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(rr => rr.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(rr => rr.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(rr => rr.InputSnapshot)
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            builder.HasIndex(rr => new { rr.ProjectId, rr.CreatedAt })
                .IsDescending(false, true)
                .HasDatabaseName("IX_RecommendationRuns_Project_CreatedAt");

            builder.HasOne(rr => rr.Project)
                .WithMany(p => p.RecommendationRuns)
                .HasForeignKey(rr => rr.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
