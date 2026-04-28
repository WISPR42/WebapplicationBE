using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.DTO.Models.Shared;

namespace WaveTShirtDigitSell.AppServices.Contracts.Product
{
    /// <summary>
    /// Contract for Product application service operations.
    /// </summary>
    public interface IProductAppService
    {
        /// <summary>
        /// Retrieves all products with optional filtering and pagination.
        /// </summary>
        /// <param name="filterDto">The filter and pagination parameters.</param>
        /// <returns>A paged result of product response DTOs.</returns>
        Task<PagedResultDto<ProductResponseDto>> GetAllProductsAsync(GetProductsFilterDto filterDto);

        /// <summary>
        /// Retrieves a single product by its identifier.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <returns>The product response DTO if found; otherwise null.</returns>
        Task<ProductResponseDto> GetProductByIdAsync(int productId);

        /// <summary>
        /// Creates a new product.
        /// </summary>
        /// <param name="dto">The create product request DTO.</param>
        /// <returns>Result containing the new product ID.</returns>
        Task<Result<int>> CreateProductAsync(CreateProductRequestDto dto);

        /// <summary>
        /// Updates an existing product.
        /// </summary>
        /// <param name="dto">The update product request DTO.</param>
        /// <returns>Result containing the updated product ID.</returns>
        Task<Result<int>> UpdateProductAsync(UpdateProductRequestDto dto);

        /// <summary>
        /// Deletes a product by its identifier.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <param name="userId">The user performing the deletion.</param>
        /// <returns>Result indicating success or failure.</returns>
        Task<Result<bool>> DeleteProductAsync(int productId, string userId);
    }
}
