using Moq;
using WaveTShirtDigitSell.Commands.Product;
using WaveTShirtDigitSell.Infrastructure.Contracts;
using Xunit;

namespace WaveTShirtDigitSell.UnitTests.Commands.Product
{
    public class DeleteProductCommandHandlerTests
    {
        private readonly Mock<IProductRepository> _mockRepository;
        private readonly DeleteProductCommandHandler _handler;

        public DeleteProductCommandHandlerTests()
        {
            _mockRepository = new Mock<IProductRepository>();
            _handler = new DeleteProductCommandHandler(_mockRepository.Object);
        }

        [Fact]
        public async Task Handle_ExistingProduct_ReturnsSuccess()
        {
            // Arrange
            var command = new DeleteProductCommand();

            _mockRepository
                .Setup(r => r.DeleteProductAsync(It.IsAny<int>()))
                .ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Value);
        }

        [Fact]
        public async Task Handle_NonExistingProduct_ReturnsFailure()
        {
            // Arrange
            var command = new DeleteProductCommand();

            _mockRepository
                .Setup(r => r.DeleteProductAsync(It.IsAny<int>()))
                .ReturnsAsync(false);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Contains("not found", result.ErrorMessage);
        }
    }
}
