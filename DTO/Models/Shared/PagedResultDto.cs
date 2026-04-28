namespace WaveTShirtDigitSell.DTO.Models.Shared
{
    /// <summary>
    /// Generic paged result wrapper for lazy loading support.
    /// </summary>
    /// <typeparam name="T">The type of items in the result.</typeparam>
    public class PagedResultDto<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNextPage => PageNumber < TotalPages;
        public bool HasPreviousPage => PageNumber > 1;
    }
}
