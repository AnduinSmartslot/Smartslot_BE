using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("Projects", t =>
            {
                t.HasCheckConstraint(
                    "CK_Projects_DateRange",
                    "[StartDate] <= [EndDate]");
                t.HasCheckConstraint(
                    "CK_Projects_EstimatedEffort",
                    "[EstimatedEffort] IS NULL OR [EstimatedEffort] > 0");
                t.HasCheckConstraint(
                    "CK_Projects_Priority",
                    "[Priority] IN (N'Low', N'Medium', N'High')");
                t.HasCheckConstraint(
                    "CK_Projects_Status",
                    "[Status] IN (N'Draft', N'Planning', N'Active', N'Completed', N'Cancelled')");
            });

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Description)
                .HasColumnType("nvarchar(max)");

            builder.Property(p => p.StartDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(p => p.EndDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(p => p.Priority)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(p => p.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(p => p.EstimatedEffort)
                .HasPrecision(10, 2);

            builder.Property(p => p.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(p => p.UpdatedAt)
                .HasColumnType("datetime2");
        }
    }
}
