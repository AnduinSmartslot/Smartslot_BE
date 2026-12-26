using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees", t =>
            {
                t.HasCheckConstraint(
                    "CK_Employees_WeeklyCapacityHours",
                    "[WeeklyCapacityHours] > 0 AND [WeeklyCapacityHours] <= 168");
                t.HasCheckConstraint(
                    "CK_Employees_Status",
                    "[Status] IN (N'Active', N'Inactive')");
            });

            builder.HasKey(e => e.Id);

            builder.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(e => e.Department)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.JobTitle)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.WeeklyCapacityHours)
                .IsRequired()
                .HasPrecision(5, 2)
                .HasDefaultValue(40.00m);

            builder.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(e => e.UpdatedAt)
                .HasColumnType("datetime2");

            builder.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("UQ_Employees_Email");

            builder.HasIndex(e => e.Status)
                .HasDatabaseName("IX_Employees_Status");
        }
    }
}
