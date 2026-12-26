namespace SmartSlot.BusinessTier.Payload.Common
{
    public class PagedResponse<T>
    {
        public int Page { get; set; }
        public int Size { get; set; }
        public int Total { get; set; }
        public int TotalPages { get; set; }
        public IList<T> Items { get; set; } = new List<T>();
    }
}
