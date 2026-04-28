using MediatR;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.DTO.Models.Shared;

namespace WaveTShirtDigitSell.Queries.Product
{
    /// <summary>
    /// Query to retrieve all products with optional filtering and pagination.
    /// Supports filtering by price range and sorting by popularity or price.
    /// </summary>
    public class GetAllProductsQuery : IRequest<PagedResultDto<ProductResponseDto>>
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
        /// Sort by price: "asc" for ascending, "desc" for descending.
        /// </summary>
        public string SortByPrice { get; set; }

        /// <summary>
        /// Page number for pagination (1-based).
        /// </summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Page size for pagination.
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
}
