namespace WaveTShirtDigitSell.DTO.Models.Product
{
    /// <summary>
    /// DTO for filtering products on the landing page.
    /// </summary>
    public class GetProductsFilterDto
    {
        /// <summary>
        /// Minimum price filter.
        /// </summary>
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Maximum price filter.
        /// </summary>
        public decimal? MaxPrice { get; set; }

        /// <summary>
        /// Sort by popularity (descending) when true.
        /// </summary>
        public bool? SortByPopularity { get; set; }

        /// <summary>
        /// Sort by price ascending when "asc", descending when "desc".
        /// </summary>
        public string SortByPrice { get; set; }

        /// <summary>
        /// Page number for lazy loading / pagination (1-based).
        /// </summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Page size for lazy loading / pagination.
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
}
