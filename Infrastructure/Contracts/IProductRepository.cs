using WaveTShirtDigitSell.Entities.Product;

namespace WaveTShirtDigitSell.Infrastructure.Contracts
{
    /// <summary>
    /// Repository contract for Product data access operations.
    /// </summary>
    public interface IProductRepository
    {
        /// <summary>
        /// Retrieves all active products.
        /// </summary>
        /// <returns>A list of all active products.</returns>
        Task<List<ProductModel>> GetAllProductsAsync();

        /// <summary>
        /// Retrieves a product by its unique identifier.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <returns>The product if found; otherwise null.</returns>
        Task<ProductModel> GetProductByIdAsync(int productId);

        /// <summary>
        /// Creates a new product.
        /// </summary>
        /// <param name="product">The product entity to create.</param>
        /// <returns>The created product with assigned ID.</returns>
        Task<ProductModel> CreateProductAsync(ProductModel product);

        /// <summary>
        /// Updates an existing product.
        /// </summary>
        /// <param name="product">The product entity with updated values.</param>
        /// <returns>The updated product.</returns>
        Task<ProductModel> UpdateProductAsync(ProductModel product);

        /// <summary>
        /// Soft-deletes a product by setting IsActive to false.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <returns>True if the product was found and deleted; otherwise false.</returns>
        Task<bool> DeleteProductAsync(int productId);
    }
}
