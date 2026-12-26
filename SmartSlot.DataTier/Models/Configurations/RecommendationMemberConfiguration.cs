using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class RecommendationMemberConfiguration : IEntityTypeConfiguration<RecommendationMember>
    {
        public void Configure(EntityTypeBuilder<RecommendationMember> builder)
        {
            builder.ToTable("RecommendationMembers", t =>
            {
                t.HasCheckConstraint(
                    "CK_RecommendationMembers_AllocatedHoursPerWeek",
                    "[AllocatedHoursPerWeek] > 0");
                t.HasCheckConstraint(
                    "CK_RecommendationMembers_PeakUtilization",
                    "[PeakUtilization] >= 0 AND [PeakUtilization] <= 100");
                t.HasCheckConstraint(
                    "CK_RecommendationMembers_IndividualScore",
                    "[IndividualScore] >= 0 AND [IndividualScore] <= 100");
                t.HasCheckConstraint(
                    "CK_RecommendationMembers_SkillScore",
                    "[SkillScore] >= 0 AND [SkillScore] <= 100");
                t.HasCheckConstraint(
                    "CK_RecommendationMembers_AvailabilityScore",
                    "[AvailabilityScore] >= 0 AND [AvailabilityScore] <= 100");
                t.HasCheckConstraint(
                    "CK_RecommendationMembers_ExperienceScore",
                    "[ExperienceScore] >= 0 AND [ExperienceScore] <= 100");
                t.HasCheckConstraint(
                    "CK_RecommendationMembers_DeadlineScore",
                    "[DeadlineScore] >= 0 AND [DeadlineScore] <= 100");
            });

            builder.HasKey(rm => rm.Id);

            builder.Property(rm => rm.AllocatedHoursPerWeek)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(rm => rm.PeakUtilization)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(rm => rm.IndividualScore)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(rm => rm.SkillScore)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(rm => rm.AvailabilityScore)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(rm => rm.ExperienceScore)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(rm => rm.DeadlineScore)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.HasIndex(rm => new { rm.TeamRecommendationId, rm.EmployeeId })
                .IsUnique()
                .HasDatabaseName("UQ_RecommendationMembers_RecommendationId_EmployeeId");

            builder.HasOne(rm => rm.TeamRecommendation)
                .WithMany(tr => tr.RecommendationMembers)
                .HasForeignKey(rm => rm.TeamRecommendationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(rm => rm.Employee)
                .WithMany(e => e.RecommendationMembers)
                .HasForeignKey(rm => rm.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(rm => rm.ProjectRequirement)
                .WithMany(pr => pr.RecommendationMembers)
                .HasForeignKey(rm => rm.ProjectRequirementId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
