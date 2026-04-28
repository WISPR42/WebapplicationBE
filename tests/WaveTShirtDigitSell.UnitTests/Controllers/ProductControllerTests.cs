using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using WaveTShirtDigitSell.AppServices.Contracts.Product;
using WaveTShirtDigitSell.Controllers;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.DTO.Models.Shared;
using Xunit;

namespace WaveTShirtDigitSell.UnitTests.Controllers
{
    public class ProductControllerTests
    {
        private readonly Mock<IProductAppService> _mockProductAppService;
        private readonly Mock<ILogger<ProductController>> _mockLogger;
        private readonly ProductController _controller;

        public ProductControllerTests()
        {
            _mockProductAppService = new Mock<IProductAppService>();
            _mockLogger = new Mock<ILogger<ProductController>>();
            _controller = new ProductController(_mockProductAppService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetAllProducts_NoFilters_ReturnsOkWithAllProducts()
        {
            // Arrange
            var filter = new GetProductsFilterDto();
            var expectedResult = new PagedResultDto<ProductResponseDto>
            {
                Items = new List<ProductResponseDto>
                {
                    new ProductResponseDto { ProductId = 1, Name = "Test Tee", Price = 29.99m, AvailableSizes = new List<string> { "S", "M", "L" } },
                    new ProductResponseDto { ProductId = 2, Name = "Wave Tee", Price = 34.99m, AvailableSizes = new List<string> { "S", "M" } }
                },
                TotalCount = 2,
                PageNumber = 1,
                PageSize = 20
            };

            _mockProductAppService
                .Setup(s => s.GetAllProductsAsync(It.IsAny<GetProductsFilterDto>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetAllProducts(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResultDto<ProductResponseDto>>(okResult.Value);
            Assert.Equal(2, returnValue.Items.Count);
            Assert.Equal(2, returnValue.TotalCount);
        }

        [Fact]
        public async Task GetAllProducts_WithPriceFilter_ReturnsFilteredProducts()
        {
            // Arrange
            var filter = new GetProductsFilterDto { MinPrice = 20, MaxPrice = 35 };
            var expectedResult = new PagedResultDto<ProductResponseDto>
            {
                Items = new List<ProductResponseDto>
                {
                    new ProductResponseDto { ProductId = 1, Name = "Test Tee", Price = 29.99m }
                },
                TotalCount = 1,
                PageNumber = 1,
                PageSize = 20
            };

            _mockProductAppService
                .Setup(s => s.GetAllProductsAsync(It.IsAny<GetProductsFilterDto>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetAllProducts(filter);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResultDto<ProductResponseDto>>(okResult.Value);
            Assert.Single(returnValue.Items);
        }

        [Fact]
        public async Task GetProductById_ExistingId_ReturnsOkWithProduct()
        {
            // Arrange
            var expectedProduct = new ProductResponseDto
            {
                ProductId = 1,
                Name = "Classic Wave Tee",
                Price = 29.99m,
                AvailableSizes = new List<string> { "S", "M", "L" }
            };

            _mockProductAppService
                .Setup(s => s.GetProductByIdAsync(1))
                .ReturnsAsync(expectedProduct);

            // Act
            var result = await _controller.GetProductById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<ProductResponseDto>(okResult.Value);
            Assert.Equal(1, returnValue.ProductId);
            Assert.Equal("Classic Wave Tee", returnValue.Name);
        }

        [Fact]
        public async Task GetProductById_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockProductAppService
                .Setup(s => s.GetProductByIdAsync(999))
                .ReturnsAsync((ProductResponseDto)null);

            // Act
            var result = await _controller.GetProductById(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task CreateProduct_ValidRequest_ReturnsCreatedResult()
        {
            // Arrange
            var request = new CreateProductRequestDto
            {
                Name = "New Tee",
                Description = "A new T-shirt",
                ImageUrl = "/images/new-tee.jpg",
                Price = 25.99m,
                IsSizeSmallAvailable = true,
                IsSizeMediumAvailable = true,
                IsSizeLargeAvailable = false,
                PopularityScore = 50,
                UserId = "user-001"
            };

            _mockProductAppService
                .Setup(s => s.CreateProductAsync(It.IsAny<CreateProductRequestDto>()))
                .ReturnsAsync(Result<int>.Success(7));

            // Act
            var result = await _controller.CreateProduct(request);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
        }

        [Fact]
        public async Task CreateProduct_FailedCreation_ReturnsBadRequest()
        {
            // Arrange
            var request = new CreateProductRequestDto
            {
                Name = "New Tee",
                Description = "A new T-shirt",
                ImageUrl = "/images/new-tee.jpg",
                Price = 25.99m
            };

            _mockProductAppService
                .Setup(s => s.CreateProductAsync(It.IsAny<CreateProductRequestDto>()))
                .ReturnsAsync(Result<int>.Failure("Creation failed."));

            // Act
            var result = await _controller.CreateProduct(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateProduct_ValidRequest_ReturnsOk()
        {
            // Arrange
            var request = new UpdateProductRequestDto
            {
                Name = "Updated Tee",
                Description = "Updated description",
                ImageUrl = "/images/updated-tee.jpg",
                Price = 35.99m,
                IsSizeSmallAvailable = true,
                IsSizeMediumAvailable = true,
                IsSizeLargeAvailable = true,
                PopularityScore = 90,
                UserId = "user-001"
            };

            _mockProductAppService
                .Setup(s => s.UpdateProductAsync(It.IsAny<UpdateProductRequestDto>()))
                .ReturnsAsync(Result<int>.Success(1));

            // Act
            var result = await _controller.UpdateProduct(1, request);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task UpdateProduct_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var request = new UpdateProductRequestDto
            {
                Name = "Updated Tee",
                Description = "Updated description",
                ImageUrl = "/images/updated-tee.jpg",
                Price = 35.99m
            };

            _mockProductAppService
                .Setup(s => s.UpdateProductAsync(It.IsAny<UpdateProductRequestDto>()))
                .ReturnsAsync(Result<int>.Failure("Product with ID 999 not found."));

            // Act
            var result = await _controller.UpdateProduct(999, request);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteProduct_ExistingId_ReturnsOk()
        {
            // Arrange
            _mockProductAppService
                .Setup(s => s.DeleteProductAsync(1, It.IsAny<string>()))
                .ReturnsAsync(Result<bool>.Success(true));

            // Act
            var result = await _controller.DeleteProduct(1);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task DeleteProduct_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockProductAppService
                .Setup(s => s.DeleteProductAsync(999, It.IsAny<string>()))
                .ReturnsAsync(Result<bool>.Failure("Product with ID 999 not found."));

            // Act
            var result = await _controller.DeleteProduct(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
