using Microsoft.AspNetCore.Mvc;
using WaveTShirtDigitSell.AppServices.Contracts.Product;
using WaveTShirtDigitSell.DTO.Models.Product;

namespace WaveTShirtDigitSell.Controllers
{
    /// <summary>
    /// API controller for Product Landing Page operations.
    /// Provides endpoints for browsing, filtering, and managing T-shirt products.
    /// </summary>
    /// <author>WaveTShirtDigitSell Team</author>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProductController : ControllerBase
    {
        private readonly IProductAppService _productAppService;
        private readonly ILogger<ProductController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductController"/> class.
        /// </summary>
        /// <param name="productAppService">The product application service.</param>
        /// <param name="logger">The logger instance.</param>
        public ProductController(
            IProductAppService productAppService,
            ILogger<ProductController> logger)
        {
            _productAppService = productAppService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all products with optional filtering and pagination.
        /// Supports filtering by price range and sorting by popularity or price.
        /// Implements lazy loading via pagination for large catalogs.
        /// </summary>
        /// <param name="filter">Optional filter and pagination parameters.</param>
        /// <returns>A paged list of products.</returns>
        /// <response code="200">Returns the paged list of products.</response>
        [HttpGet]
        [ProducesResponseType(typeof(DTO.Models.Shared.PagedResultDto<ProductResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllProducts([FromQuery] GetProductsFilterDto filter)
        {
            _logger.LogInformation(
                "Retrieving products with filters - MinPrice: {MinPrice}, MaxPrice: {MaxPrice}, SortByPopularity: {SortByPopularity}, SortByPrice: {SortByPrice}, Page: {PageNumber}, PageSize: {PageSize}",
                filter.MinPrice, filter.MaxPrice, filter.SortByPopularity, filter.SortByPrice, filter.PageNumber, filter.PageSize);

            var result = await _productAppService.GetAllProductsAsync(filter);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a single product by its identifier.
        /// Used when a customer selects a product to view detailed information.
        /// </summary>
        /// <param name="id">The product identifier.</param>
        /// <returns>The product details.</returns>
        /// <response code="200">Returns the product details.</response>
        /// <response code="404">Product not found.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProductById(int id)
        {
            _logger.LogInformation("Retrieving product with ID: {ProductId}", id);

            var result = await _productAppService.GetProductByIdAsync(id);

            if (result == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found.", id);
                return NotFound(new { Message = $"Product with ID {id} not found." });
            }

            return Ok(result);
        }

        /// <summary>
        /// Creates a new T-shirt product in the catalog.
        /// </summary>
        /// <param name="request">The create product request.</param>
        /// <returns>The ID of the newly created product.</returns>
        /// <response code="201">Product created successfully.</response>
        /// <response code="400">Invalid request data.</response>
        [HttpPost]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequestDto request)
        {
            _logger.LogInformation("Creating new product: {ProductName}", request.Name);

            if (request == null)
            {
                return BadRequest(new { Message = "Request body cannot be null." });
            }

            var result = await _productAppService.CreateProductAsync(request);

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Failed to create product: {Error}", result.ErrorMessage);
                return BadRequest(new { Message = result.ErrorMessage });
            }

            _logger.LogInformation("Product created successfully with ID: {ProductId}", result.Value);
            return CreatedAtAction(
                nameof(GetProductById),
                new { id = result.Value },
                new { ProductId = result.Value, Message = "Product created successfully." });
        }

        /// <summary>
        /// Updates an existing T-shirt product.
        /// </summary>
        /// <param name="id">The product identifier.</param>
        /// <param name="request">The update product request.</param>
        /// <returns>The ID of the updated product.</returns>
        /// <response code="200">Product updated successfully.</response>
        /// <response code="400">Invalid request data.</response>
        /// <response code="404">Product not found.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductRequestDto request)
        {
            _logger.LogInformation("Updating product with ID: {ProductId}", id);

            if (request == null)
            {
                return BadRequest(new { Message = "Request body cannot be null." });
            }

            request.ProductId = id;
            var result = await _productAppService.UpdateProductAsync(request);

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Failed to update product {ProductId}: {Error}", id, result.ErrorMessage);

                if (result.ErrorMessage.Contains("not found"))
                {
                    return NotFound(new { Message = result.ErrorMessage });
                }

                return BadRequest(new { Message = result.ErrorMessage });
            }

            _logger.LogInformation("Product {ProductId} updated successfully.", id);
            return Ok(new { ProductId = result.Value, Message = "Product updated successfully." });
        }

        /// <summary>
        /// Deletes a T-shirt product from the catalog (soft delete).
        /// </summary>
        /// <param name="id">The product identifier.</param>
        /// <returns>Success or failure indication.</returns>
        /// <response code="200">Product deleted successfully.</response>
        /// <response code="404">Product not found.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            _logger.LogInformation("Deleting product with ID: {ProductId}", id);

            var result = await _productAppService.DeleteProductAsync(id, "system");

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Failed to delete product {ProductId}: {Error}", id, result.ErrorMessage);
                return NotFound(new { Message = result.ErrorMessage });
            }

            _logger.LogInformation("Product {ProductId} deleted successfully.", id);
            return Ok(new { Message = "Product deleted successfully." });
        }
    }
}
