using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class TeamRecommendationConfiguration : IEntityTypeConfiguration<TeamRecommendation>
    {
        public void Configure(EntityTypeBuilder<TeamRecommendation> builder)
        {
            builder.ToTable("TeamRecommendations", t =>
            {
                t.HasCheckConstraint(
                    "CK_TeamRecommendations_Rank",
                    "[Rank] > 0");
                t.HasCheckConstraint(
                    "CK_TeamRecommendations_TotalScore",
                    "[TotalScore] >= 0 AND [TotalScore] <= 100");
                t.HasCheckConstraint(
                    "CK_TeamRecommendations_AverageIndividualScore",
                    "[AverageIndividualScore] >= 0 AND [AverageIndividualScore] <= 100");
                t.HasCheckConstraint(
                    "CK_TeamRecommendations_WorkloadBalanceScore",
                    "[WorkloadBalanceScore] >= 0 AND [WorkloadBalanceScore] <= 100");
                t.HasCheckConstraint(
                    "CK_TeamRecommendations_Status",
                    "[Status] IN (N'Suggested', N'Approved', N'Rejected', N'Modified')");
            });

            builder.HasKey(tr => tr.Id);

            builder.Property(tr => tr.Rank)
                .IsRequired();

            builder.Property(tr => tr.IsPartialTeam)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(tr => tr.TotalScore)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(tr => tr.AverageIndividualScore)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(tr => tr.WorkloadBalanceScore)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(tr => tr.Explanation)
                .HasColumnType("nvarchar(max)");

            builder.Property(tr => tr.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(tr => tr.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            // Unique rank per run & complete/partial bucket for original recommendations
            builder.HasIndex(tr => new { tr.RecommendationRunId, tr.IsPartialTeam, tr.Rank })
                .IsUnique()
                .HasFilter("[ParentRecommendationId] IS NULL")
                .HasDatabaseName("UQ_TeamRecommendations_Run_Partial_Rank");

            builder.HasOne(tr => tr.RecommendationRun)
                .WithMany(rr => rr.TeamRecommendations)
                .HasForeignKey(tr => tr.RecommendationRunId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(tr => tr.ParentRecommendation)
                .WithMany(p => p.ChildRecommendations)
                .HasForeignKey(tr => tr.ParentRecommendationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
