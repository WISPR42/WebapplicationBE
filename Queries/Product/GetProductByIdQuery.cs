using MediatR;
using WaveTShirtDigitSell.DTO.Models.Product;

namespace WaveTShirtDigitSell.Queries.Product
{
    /// <summary>
    /// Query to retrieve a single product by its identifier.
    /// </summary>
    public class GetProductByIdQuery : IRequest<ProductResponseDto>
    {
        /// <summary>
        /// The product identifier.
        /// </summary>
        public int ProductId { get; set; }
    }
}
