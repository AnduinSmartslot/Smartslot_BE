using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class AssignmentDecisionConfiguration : IEntityTypeConfiguration<AssignmentDecision>
    {
        public void Configure(EntityTypeBuilder<AssignmentDecision> builder)
        {
            builder.ToTable("AssignmentDecisions", t =>
            {
                t.HasCheckConstraint(
                    "CK_AssignmentDecisions_Decision",
                    "[Decision] IN (N'Approved', N'Rejected', N'Modified')");
            });

            builder.HasKey(ad => ad.Id);

            builder.Property(ad => ad.Decision)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(ad => ad.Note)
                .HasColumnType("nvarchar(max)");

            builder.Property(ad => ad.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasOne(ad => ad.TeamRecommendation)
                .WithMany(tr => tr.AssignmentDecisions)
                .HasForeignKey(ad => ad.TeamRecommendationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ad => ad.Manager)
                .WithMany(u => u.AssignmentDecisions)
                .HasForeignKey(ad => ad.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
