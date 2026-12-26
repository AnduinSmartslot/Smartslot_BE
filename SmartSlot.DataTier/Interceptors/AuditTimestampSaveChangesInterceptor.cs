using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SmartSlot.DataTier.Abstractions;

namespace SmartSlot.DataTier.Interceptors
{
    public class AuditTimestampSaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly IClock _clock;

        public AuditTimestampSaveChangesInterceptor(IClock clock)
        {
            _clock = clock;
        }

        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            ApplyTimestamps(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            ApplyTimestamps(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void ApplyTimestamps(DbContext? context)
        {
            if (context == null)
            {
                return;
            }

            var utcNow = _clock.UtcNow;

            foreach (var entry in context.ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Added)
                {
                    SetDateTimeProperty(entry, "CreatedAt", utcNow, onlyIfDefault: true);
                }

                if (entry.State == EntityState.Modified)
                {
                    SetDateTimeProperty(entry, "UpdatedAt", utcNow, onlyIfDefault: false);
                }
            }
        }

        private static void SetDateTimeProperty(
            EntityEntry entry,
            string propertyName,
            DateTime value,
            bool onlyIfDefault)
        {
            var property = entry.Metadata.FindProperty(propertyName);

            if (property == null ||
                (property.ClrType != typeof(DateTime) && property.ClrType != typeof(DateTime?)))
            {
                return;
            }

            var propEntry = entry.Property(propertyName);
            if (onlyIfDefault && propEntry.CurrentValue is DateTime existing && existing != default)
            {
                return;
            }

            propEntry.CurrentValue = value;
        }
    }
}
