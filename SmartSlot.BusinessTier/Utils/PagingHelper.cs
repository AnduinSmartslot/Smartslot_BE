namespace SmartSlot.BusinessTier.Utils
{
    public static class PagingHelper
    {
        public static (int Page, int Size) Normalize(int page, int size, int defaultSize = 10, int maxSize = 100)
        {
            var normalizedPage = page < 1 ? 1 : page;
            var normalizedSize = size < 1 ? defaultSize : Math.Min(size, maxSize);
            return (normalizedPage, normalizedSize);
        }
    }
}
