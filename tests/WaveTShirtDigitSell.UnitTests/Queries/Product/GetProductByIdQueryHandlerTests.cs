using AutoMapper;
using Moq;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.Entities.Product;
using WaveTShirtDigitSell.Infrastructure.Contracts;
using WaveTShirtDigitSell.Queries.Product;
using Xunit;

namespace WaveTShirtDigitSell.UnitTests.Queries.Product
{
    public class GetProductByIdQueryHandlerTests
    {
        private readonly Mock<IProductRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetProductByIdQueryHandler _handler;

        public GetProductByIdQueryHandlerTests()
        {
            _mockRepository = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper>();
            _handler = new GetProductByIdQueryHandler(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Handle_ExistingProduct_ReturnsProductDto()
        {
            // Arrange
            var query = new GetProductByIdQuery { ProductId = 1 };
            var product = new ProductModel
            {
                ProductId = 1,
                Name = "Classic Wave Tee",
                Price = 29.99m,
                IsSizeSmallAvailable = true,
                IsSizeMediumAvailable = true,
                IsSizeLargeAvailable = true
            };
            var expectedDto = new ProductResponseDto
            {
                ProductId = 1,
                Name = "Classic Wave Tee",
                Price = 29.99m,
                AvailableSizes = new List<string> { "S", "M", "L" }
            };

            _mockRepository
                .Setup(r => r.GetProductByIdAsync(1))
                .ReturnsAsync(product);

            _mockMapper
                .Setup(m => m.Map<ProductResponseDto>(product))
                .Returns(expectedDto);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.ProductId);
            Assert.Equal("Classic Wave Tee", result.Name);
            Assert.Equal(3, result.AvailableSizes.Count);
        }

        [Fact]
        public async Task Handle_NonExistingProduct_ReturnsNull()
        {
            // Arrange
            var query = new GetProductByIdQuery { ProductId = 999 };

            _mockRepository
                .Setup(r => r.GetProductByIdAsync(999))
                .ReturnsAsync((ProductModel)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.Null(result);
        }
    }
}
