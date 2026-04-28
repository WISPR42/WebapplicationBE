using AutoMapper;
using MediatR;
using WaveTShirtDigitSell.DTO.Models.Shared;
using WaveTShirtDigitSell.Entities.Product;
using WaveTShirtDigitSell.Infrastructure.Contracts;

namespace WaveTShirtDigitSell.Commands.Product
{
    /// <summary>
    /// Handler for creating a new product.
    /// </summary>
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<int>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProductCommandHandler"/> class.
        /// </summary>
        /// <param name="productRepository">The product repository.</param>
        /// <param name="mapper">The AutoMapper instance.</param>
        public CreateProductCommandHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Handles the create product command.
        /// </summary>
        /// <param name="request">The create product command.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>Result containing the new product ID.</returns>
        public async Task<Result<int>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<ProductModel>(request);
            entity.CreatedBy = request.CreatedBy;
            entity.CreatedDate = DateTime.UtcNow;

            var result = await _productRepository.CreateProductAsync(entity);
            return Result<int>.Success(result.ProductId);
        }
    }
}
