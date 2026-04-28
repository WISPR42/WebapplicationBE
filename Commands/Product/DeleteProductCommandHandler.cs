using MediatR;
using WaveTShirtDigitSell.DTO.Models.Shared;
using WaveTShirtDigitSell.Infrastructure.Contracts;

namespace WaveTShirtDigitSell.Commands.Product
{
    /// <summary>
    /// Handler for deleting a product.
    /// </summary>
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result<bool>>
    {
        private readonly IProductRepository _productRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteProductCommandHandler"/> class.
        /// </summary>
        /// <param name="productRepository">The product repository.</param>
        public DeleteProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        /// <summary>
        /// Handles the delete product command.
        /// </summary>
        /// <param name="request">The delete product command.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>Result indicating success or failure.</returns>
        public async Task<Result<bool>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var result = await _productRepository.DeleteProductAsync(request.ProductId);

            if (!result)
            {
                return Result<bool>.Failure($"Product with ID {request.ProductId} not found.");
            }

            return Result<bool>.Success(true);
        }
    }
}
