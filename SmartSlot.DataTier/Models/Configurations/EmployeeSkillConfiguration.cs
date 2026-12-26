using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class EmployeeSkillConfiguration : IEntityTypeConfiguration<EmployeeSkill>
    {
        public void Configure(EntityTypeBuilder<EmployeeSkill> builder)
        {
            builder.ToTable("EmployeeSkills", t =>
            {
                t.HasCheckConstraint(
                    "CK_EmployeeSkills_ProficiencyLevel",
                    "[ProficiencyLevel] BETWEEN 1 AND 5");
                t.HasCheckConstraint(
                    "CK_EmployeeSkills_YearsOfExperience",
                    "[YearsOfExperience] >= 0");
            });

            builder.HasKey(es => es.Id);

            builder.Property(es => es.ProficiencyLevel)
                .IsRequired();

            builder.Property(es => es.YearsOfExperience)
                .IsRequired()
                .HasPrecision(4, 1);

            builder.HasIndex(es => new { es.EmployeeId, es.SkillId })
                .IsUnique()
                .HasDatabaseName("UQ_EmployeeSkills_EmployeeId_SkillId");

            builder.HasIndex(es => new { es.SkillId, es.ProficiencyLevel })
                .HasDatabaseName("IX_EmployeeSkills_SkillId");

            builder.HasOne(es => es.Employee)
                .WithMany(e => e.EmployeeSkills)
                .HasForeignKey(es => es.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(es => es.Skill)
                .WithMany(s => s.EmployeeSkills)
                .HasForeignKey(es => es.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
