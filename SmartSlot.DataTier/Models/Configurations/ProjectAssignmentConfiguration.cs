using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class ProjectAssignmentConfiguration : IEntityTypeConfiguration<ProjectAssignment>
    {
        public void Configure(EntityTypeBuilder<ProjectAssignment> builder)
        {
            builder.ToTable("ProjectAssignments", t =>
            {
                t.HasCheckConstraint(
                    "CK_ProjectAssignments_DateRange",
                    "[StartDate] <= [EndDate]");
                t.HasCheckConstraint(
                    "CK_ProjectAssignments_AllocatedHoursPerWeek",
                    "[AllocatedHoursPerWeek] > 0");
                t.HasCheckConstraint(
                    "CK_ProjectAssignments_Status",
                    "[Status] IN (N'Proposed', N'Confirmed', N'Cancelled')");
            });

            builder.HasKey(pa => pa.Id);

            builder.Property(pa => pa.AllocatedHoursPerWeek)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(pa => pa.StartDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(pa => pa.EndDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(pa => pa.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(pa => pa.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(pa => pa.UpdatedAt)
                .HasColumnType("datetime2");

            builder.HasIndex(pa => new { pa.EmployeeId, pa.Status, pa.StartDate, pa.EndDate })
                .HasDatabaseName("IX_ProjectAssignments_Emp_Status_Dates");

            builder.HasIndex(pa => new { pa.ProjectId, pa.Status })
                .HasDatabaseName("IX_ProjectAssignments_Project_Status");

            builder.HasOne(pa => pa.Project)
                .WithMany(p => p.ProjectAssignments)
                .HasForeignKey(pa => pa.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pa => pa.Employee)
                .WithMany(e => e.ProjectAssignments)
                .HasForeignKey(pa => pa.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pa => pa.ProjectRequirement)
                .WithMany(pr => pr.ProjectAssignments)
                .HasForeignKey(pa => pa.ProjectRequirementId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pa => pa.TeamRecommendation)
                .WithMany(tr => tr.ProjectAssignments)
                .HasForeignKey(pa => pa.TeamRecommendationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
