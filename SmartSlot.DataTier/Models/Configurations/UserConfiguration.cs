using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;

namespace SmartSlot.DataTier.Models.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        // BCrypt hash of demo password "test123". Never store plain-text passwords.
        public const string DefaultPasswordHash = "$2a$11$/mbR6fwcmC.dEzwIyc/uzOb3mAKxBuauuid1Sirq4ecLSqD/DOXa2";

        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users", t =>
            {
                t.HasCheckConstraint(
                    "CK_Users_Role",
                    "[Role] IN (N'Manager', N'Admin')");
                t.HasCheckConstraint(
                    "CK_Users_Status",
                    "[Status] IN (N'Active', N'Inactive')");
                t.HasCheckConstraint(
                    "CK_Users_FailedLoginCount",
                    "[FailedLoginCount] >= 0");
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(u => u.Role)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(u => u.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(u => u.FailedLoginCount)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(u => u.LockoutEndAt)
                .HasColumnType("datetime2");

            builder.Property(u => u.LastLoginAt)
                .HasColumnType("datetime2");

            builder.Property(u => u.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(u => u.UpdatedAt)
                .HasColumnType("datetime2");

            builder.HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("UQ_Users_Email");

            builder.HasIndex(u => u.Status)
                .HasDatabaseName("IX_Users_Status");

            var seedCreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new User
                {
                    Id = 1,
                    FullName = "Default Project Manager",
                    Email = "manager@smartslot.local",
                    PasswordHash = DefaultPasswordHash,
                    Role = UserRole.Manager,
                    Status = RecordStatus.Active,
                    FailedLoginCount = 0,
                    CreatedAt = seedCreatedAt
                },
                new User
                {
                    Id = 2,
                    FullName = "Default Admin",
                    Email = "admin@smartslot.local",
                    PasswordHash = DefaultPasswordHash,
                    Role = UserRole.Admin,
                    Status = RecordStatus.Active,
                    FailedLoginCount = 0,
                    CreatedAt = seedCreatedAt
                });
        }
    }
}
