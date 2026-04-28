using AutoMapper;
using MediatR;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.DTO.Models.Shared;
using WaveTShirtDigitSell.Infrastructure.Contracts;

namespace WaveTShirtDigitSell.Queries.Product
{
    /// <summary>
    /// Handler for retrieving all products with filtering and pagination.
    /// </summary>
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, PagedResultDto<ProductResponseDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAllProductsQueryHandler"/> class.
        /// </summary>
        /// <param name="productRepository">The product repository.</param>
        /// <param name="mapper">The AutoMapper instance.</param>
        public GetAllProductsQueryHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Handles the get all products query with filtering and pagination.
        /// </summary>
        /// <param name="request">The query with filter parameters.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A paged result of product response DTOs.</returns>
        public async Task<PagedResultDto<ProductResponseDto>> Handle(
            GetAllProductsQuery request,
            CancellationToken cancellationToken)
        {
            var allProducts = await _productRepository.GetAllProductsAsync();

            // Apply price range filter
            if (request.MinPrice.HasValue)
            {
                allProducts = allProducts
                    .Where(p => p.Price >= request.MinPrice.Value)
                    .ToList();
            }

            if (request.MaxPrice.HasValue)
            {
                allProducts = allProducts
                    .Where(p => p.Price <= request.MaxPrice.Value)
                    .ToList();
            }

            // Apply sorting
            if (request.SortByPopularity.HasValue && request.SortByPopularity.Value)
            {
                allProducts = allProducts
                    .OrderByDescending(p => p.PopularityScore)
                    .ToList();
            }
            else if (!string.IsNullOrWhiteSpace(request.SortByPrice))
            {
                allProducts = request.SortByPrice.ToLowerInvariant() switch
                {
                    "asc" => allProducts.OrderBy(p => p.Price).ToList(),
                    "desc" => allProducts.OrderByDescending(p => p.Price).ToList(),
                    _ => allProducts
                };
            }

            // Calculate pagination
            var totalCount = allProducts.Count;
            var pagedProducts = allProducts
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var productDtos = _mapper.Map<List<ProductResponseDto>>(pagedProducts);

            return new PagedResultDto<ProductResponseDto>
            {
                Items = productDtos,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
