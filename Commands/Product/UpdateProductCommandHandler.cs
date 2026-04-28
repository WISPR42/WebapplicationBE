using AutoMapper;
using MediatR;
using WaveTShirtDigitSell.DTO.Models.Shared;
using WaveTShirtDigitSell.Entities.Product;
using WaveTShirtDigitSell.Infrastructure.Contracts;

namespace WaveTShirtDigitSell.Commands.Product
{
    /// <summary>
    /// Handler for updating an existing product.
    /// </summary>
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result<int>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProductCommandHandler"/> class.
        /// </summary>
        /// <param name="productRepository">The product repository.</param>
        /// <param name="mapper">The AutoMapper instance.</param>
        public UpdateProductCommandHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Handles the update product command.
        /// </summary>
        /// <param name="request">The update product command.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>Result containing the updated product ID.</returns>
        public async Task<Result<int>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var existing = await _productRepository.GetProductByIdAsync(request.ProductId);

            if (existing == null)
            {
                return Result<int>.Failure($"Product with ID {request.ProductId} not found.");
            }

            var entity = _mapper.Map<ProductModel>(request);
            entity.ModifiedBy = request.ModifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;

            var result = await _productRepository.UpdateProductAsync(entity);

            if (result == null)
            {
                return Result<int>.Failure($"Failed to update product with ID {request.ProductId}.");
            }

            return Result<int>.Success(result.ProductId);
        }
    }
}
