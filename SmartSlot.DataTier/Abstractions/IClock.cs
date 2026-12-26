namespace SmartSlot.DataTier.Abstractions
{
    public interface IClock
    {
        /// <summary>Current time in the configured application timezone (default: Vietnam UTC+7).</summary>
        DateTime Now { get; }

        /// <summary>Current UTC time for database audit timestamps.</summary>
        DateTime UtcNow { get; }
    }
}
