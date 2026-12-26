using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class EmployeeAvailabilityConfiguration : IEntityTypeConfiguration<EmployeeAvailability>
    {
        public void Configure(EntityTypeBuilder<EmployeeAvailability> builder)
        {
            builder.ToTable("EmployeeAvailabilities", t =>
            {
                t.HasCheckConstraint(
                    "CK_EmployeeAvailabilities_DateRange",
                    "[StartDate] <= [EndDate]");
                t.HasCheckConstraint(
                    "CK_EmployeeAvailabilities_UnavailableHoursPerWeek",
                    "[UnavailableHoursPerWeek] > 0 AND [UnavailableHoursPerWeek] <= 168");
            });

            builder.HasKey(ea => ea.Id);

            builder.Property(ea => ea.StartDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(ea => ea.EndDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(ea => ea.UnavailableHoursPerWeek)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(ea => ea.Reason)
                .HasMaxLength(255);

            builder.HasIndex(ea => new { ea.EmployeeId, ea.StartDate, ea.EndDate })
                .HasDatabaseName("IX_EmployeeAvailabilities_Emp_Dates");

            builder.HasOne(ea => ea.Employee)
                .WithMany(e => e.EmployeeAvailabilities)
                .HasForeignKey(ea => ea.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
