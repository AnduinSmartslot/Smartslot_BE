using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class ProjectRequirementConfiguration : IEntityTypeConfiguration<ProjectRequirement>
    {
        public void Configure(EntityTypeBuilder<ProjectRequirement> builder)
        {
            builder.ToTable("ProjectRequirements", t =>
            {
                t.HasCheckConstraint(
                    "CK_ProjectRequirements_RequiredHeadcount",
                    "[RequiredHeadcount] > 0");
                t.HasCheckConstraint(
                    "CK_ProjectRequirements_RequiredHoursPerWeek",
                    "[RequiredHoursPerWeek] > 0");
                t.HasCheckConstraint(
                    "CK_ProjectRequirements_MinExperienceYears",
                    "[MinExperienceYears] >= 0");
            });

            builder.HasKey(pr => pr.Id);

            builder.Property(pr => pr.RoleName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(pr => pr.RequiredHeadcount)
                .IsRequired();

            builder.Property(pr => pr.RequiredHoursPerWeek)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(pr => pr.MinExperienceYears)
                .IsRequired()
                .HasPrecision(4, 1);

            builder.Property(pr => pr.IsMandatory)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasIndex(pr => new { pr.ProjectId, pr.RoleName })
                .IsUnique()
                .HasDatabaseName("UQ_ProjectRequirements_ProjectId_RoleName");

            builder.HasOne(pr => pr.Project)
                .WithMany(p => p.ProjectRequirements)
                .HasForeignKey(pr => pr.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
