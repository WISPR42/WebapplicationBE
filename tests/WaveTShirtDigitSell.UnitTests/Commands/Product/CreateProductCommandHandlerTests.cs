using AutoMapper;
using Moq;
using WaveTShirtDigitSell.Commands.Product;
using WaveTShirtDigitSell.Entities.Product;
using WaveTShirtDigitSell.Infrastructure.Contracts;
using Xunit;

namespace WaveTShirtDigitSell.UnitTests.Commands.Product
{
    public class CreateProductCommandHandlerTests
    {
        private readonly Mock<IProductRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly CreateProductCommandHandler _handler;

        public CreateProductCommandHandlerTests()
        {
            _mockRepository = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper>();
            _handler = new CreateProductCommandHandler(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Handle_ValidCommand_ReturnsSuccessWithProductId()
        {
            // Arrange
            var command = new CreateProductCommand();
            var entity = new ProductModel { ProductId = 0, Name = "Test Tee" };
            var createdEntity = new ProductModel { ProductId = 7, Name = "Test Tee" };

            _mockMapper
                .Setup(m => m.Map<ProductModel>(command))
                .Returns(entity);

            _mockRepository
                .Setup(r => r.CreateProductAsync(It.IsAny<ProductModel>()))
                .ReturnsAsync(createdEntity);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(7, result.Value);
        }
    }
}
