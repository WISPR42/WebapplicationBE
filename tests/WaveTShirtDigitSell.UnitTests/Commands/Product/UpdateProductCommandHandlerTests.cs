using AutoMapper;
using Moq;
using WaveTShirtDigitSell.Commands.Product;
using WaveTShirtDigitSell.Entities.Product;
using WaveTShirtDigitSell.Infrastructure.Contracts;
using Xunit;

namespace WaveTShirtDigitSell.UnitTests.Commands.Product
{
    public class UpdateProductCommandHandlerTests
    {
        private readonly Mock<IProductRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly UpdateProductCommandHandler _handler;

        public UpdateProductCommandHandlerTests()
        {
            _mockRepository = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper>();
            _handler = new UpdateProductCommandHandler(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Handle_ExistingProduct_ReturnsSuccessWithProductId()
        {
            // Arrange
            var command = new UpdateProductCommand();
            var existingEntity = new ProductModel { ProductId = 1, Name = "Old Tee" };
            var mappedEntity = new ProductModel { ProductId = 1, Name = "Updated Tee" };
            var updatedEntity = new ProductModel { ProductId = 1, Name = "Updated Tee" };

            _mockRepository
                .Setup(r => r.GetProductByIdAsync(It.IsAny<int>()))
                .ReturnsAsync(existingEntity);

            _mockMapper
                .Setup(m => m.Map<ProductModel>(command))
                .Returns(mappedEntity);

            _mockRepository
                .Setup(r => r.UpdateProductAsync(It.IsAny<ProductModel>()))
                .ReturnsAsync(updatedEntity);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(1, result.Value);
        }

        [Fact]
        public async Task Handle_NonExistingProduct_ReturnsFailure()
        {
            // Arrange
            var command = new UpdateProductCommand();

            _mockRepository
                .Setup(r => r.GetProductByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((ProductModel)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Contains("not found", result.ErrorMessage);
        }
    }
}
