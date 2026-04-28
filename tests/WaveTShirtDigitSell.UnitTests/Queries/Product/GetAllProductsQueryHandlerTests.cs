using AutoMapper;
using Moq;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.Entities.Product;
using WaveTShirtDigitSell.Infrastructure.Contracts;
using WaveTShirtDigitSell.Queries.Product;
using Xunit;

namespace WaveTShirtDigitSell.UnitTests.Queries.Product
{
    public class GetAllProductsQueryHandlerTests
    {
        private readonly Mock<IProductRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetAllProductsQueryHandler _handler;

        public GetAllProductsQueryHandlerTests()
        {
            _mockRepository = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper>();
            _handler = new GetAllProductsQueryHandler(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Handle_NoFilters_ReturnsAllProducts()
        {
            // Arrange
            var query = new GetAllProductsQuery { PageNumber = 1, PageSize = 20 };
            var products = new List<ProductModel>
            {
                new ProductModel { ProductId = 1, Name = "Tee 1", Price = 29.99m, IsActive = true },
                new ProductModel { ProductId = 2, Name = "Tee 2", Price = 34.99m, IsActive = true }
            };
            var productDtos = new List<ProductResponseDto>
            {
                new ProductResponseDto { ProductId = 1, Name = "Tee 1", Price = 29.99m },
                new ProductResponseDto { ProductId = 2, Name = "Tee 2", Price = 34.99m }
            };

            _mockRepository
                .Setup(r => r.GetAllProductsAsync())
                .ReturnsAsync(products);

            _mockMapper
                .Setup(m => m.Map<List<ProductResponseDto>>(It.IsAny<List<ProductModel>>()))
                .Returns(productDtos);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count);
            Assert.Equal(1, result.PageNumber);
        }

        [Fact]
        public async Task Handle_WithPriceFilter_ReturnsFilteredProducts()
        {
            // Arrange
            var query = new GetAllProductsQuery { MinPrice = 30, MaxPrice = 40, PageNumber = 1, PageSize = 20 };
            var products = new List<ProductModel>
            {
                new ProductModel { ProductId = 1, Name = "Tee 1", Price = 29.99m, IsActive = true },
                new ProductModel { ProductId = 2, Name = "Tee 2", Price = 34.99m, IsActive = true },
                new ProductModel { ProductId = 3, Name = "Tee 3", Price = 44.99m, IsActive = true }
            };
            var filteredDtos = new List<ProductResponseDto>
            {
                new ProductResponseDto { ProductId = 2, Name = "Tee 2", Price = 34.99m }
            };

            _mockRepository
                .Setup(r => r.GetAllProductsAsync())
                .ReturnsAsync(products);

            _mockMapper
                .Setup(m => m.Map<List<ProductResponseDto>>(It.IsAny<List<ProductModel>>()))
                .Returns(filteredDtos);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Equal(1, result.TotalCount);
        }

        [Fact]
        public async Task Handle_SortByPopularity_ReturnsSortedProducts()
        {
            // Arrange
            var query = new GetAllProductsQuery { SortByPopularity = true, PageNumber = 1, PageSize = 20 };
            var products = new List<ProductModel>
            {
                new ProductModel { ProductId = 1, Name = "Tee 1", PopularityScore = 50, IsActive = true },
                new ProductModel { ProductId = 2, Name = "Tee 2", PopularityScore = 90, IsActive = true }
            };

            _mockRepository
                .Setup(r => r.GetAllProductsAsync())
                .ReturnsAsync(products);

            _mockMapper
                .Setup(m => m.Map<List<ProductResponseDto>>(It.IsAny<List<ProductModel>>()))
                .Returns((List<ProductModel> src) => src.Select(p => new ProductResponseDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    PopularityScore = p.PopularityScore
                }).ToList());

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Equal(2, result.Items.Count);
            Assert.Equal(2, result.Items[0].ProductId); // Higher popularity first
        }
    }
}
