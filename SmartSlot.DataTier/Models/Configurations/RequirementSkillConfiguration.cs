using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class RequirementSkillConfiguration : IEntityTypeConfiguration<RequirementSkill>
    {
        public void Configure(EntityTypeBuilder<RequirementSkill> builder)
        {
            builder.ToTable("RequirementSkills", t =>
            {
                t.HasCheckConstraint(
                    "CK_RequirementSkills_RequiredLevel",
                    "[RequiredLevel] BETWEEN 1 AND 5");
                t.HasCheckConstraint(
                    "CK_RequirementSkills_Weight",
                    "[Weight] > 0 AND [Weight] <= 100");
            });

            builder.HasKey(rs => rs.Id);

            builder.Property(rs => rs.RequiredLevel)
                .IsRequired();

            builder.Property(rs => rs.Weight)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(rs => rs.IsMandatory)
                .IsRequired();

            builder.HasIndex(rs => new { rs.ProjectRequirementId, rs.SkillId })
                .IsUnique()
                .HasDatabaseName("UQ_RequirementSkills_RequirementId_SkillId");

            builder.HasOne(rs => rs.ProjectRequirement)
                .WithMany(pr => pr.RequirementSkills)
                .HasForeignKey(rs => rs.ProjectRequirementId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(rs => rs.Skill)
                .WithMany(s => s.RequirementSkills)
                .HasForeignKey(rs => rs.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
