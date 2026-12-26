using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class PasswordResetTokenConfiguration : IEntityTypeConfiguration<PasswordResetToken>
    {
        public void Configure(EntityTypeBuilder<PasswordResetToken> builder)
        {
            builder.ToTable("PasswordResetTokens", t =>
            {
                t.HasCheckConstraint(
                    "CK_PasswordResetTokens_ExpiresAt",
                    "[ExpiresAt] > [CreatedAt]");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TokenHash)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(x => x.ExpiresAt)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(x => x.UsedAt)
                .HasColumnType("datetime2");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasIndex(x => x.TokenHash)
                .IsUnique()
                .HasDatabaseName("UQ_PasswordResetTokens_TokenHash");

            builder.HasIndex(x => new { x.UserId, x.ExpiresAt })
                .HasDatabaseName("IX_PasswordResetTokens_UserId_ExpiresAt");

            builder.HasOne(x => x.User)
                .WithMany(u => u.PasswordResetTokens)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
