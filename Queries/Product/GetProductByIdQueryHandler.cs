using AutoMapper;
using MediatR;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.Infrastructure.Contracts;

namespace WaveTShirtDigitSell.Queries.Product
{
    /// <summary>
    /// Handler for retrieving a single product by ID.
    /// </summary>
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductResponseDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetProductByIdQueryHandler"/> class.
        /// </summary>
        /// <param name="productRepository">The product repository.</param>
        /// <param name="mapper">The AutoMapper instance.</param>
        public GetProductByIdQueryHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Handles the get product by ID query.
        /// </summary>
        /// <param name="request">The query with product ID.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The product response DTO if found; otherwise null.</returns>
        public async Task<ProductResponseDto> Handle(
            GetProductByIdQuery request,
            CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetProductByIdAsync(request.ProductId);

            if (product == null)
            {
                return null;
            }

            return _mapper.Map<ProductResponseDto>(product);
        }
    }
}
