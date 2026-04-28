using FluentValidation.TestHelper;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.Validators.Product;
using Xunit;

namespace WaveTShirtDigitSell.UnitTests.Validators.Product
{
    public class CreateProductRequestValidatorTests
    {
        private readonly CreateProductRequestValidator _validator;

        public CreateProductRequestValidatorTests()
        {
            _validator = new CreateProductRequestValidator();
        }

        [Fact]
        public void Validate_ValidRequest_ShouldNotHaveErrors()
        {
            // Arrange
            var request = new CreateProductRequestDto
            {
                Name = "Test Tee",
                Description = "A test T-shirt",
                ImageUrl = "/images/test.jpg",
                Price = 29.99m,
                PopularityScore = 50
            };

            // Act
            var result = _validator.TestValidate(request);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_EmptyName_ShouldHaveError()
        {
            // Arrange
            var request = new CreateProductRequestDto
            {
                Name = "",
                Description = "A test T-shirt",
                ImageUrl = "/images/test.jpg",
                Price = 29.99m
            };

            // Act
            var result = _validator.TestValidate(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name);
        }

        [Fact]
        public void Validate_ZeroPrice_ShouldHaveError()
        {
            // Arrange
            var request = new CreateProductRequestDto
            {
                Name = "Test Tee",
                Description = "A test T-shirt",
                ImageUrl = "/images/test.jpg",
                Price = 0
            };

            // Act
            var result = _validator.TestValidate(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Price);
        }

        [Fact]
        public void Validate_NegativePrice_ShouldHaveError()
        {
            // Arrange
            var request = new CreateProductRequestDto
            {
                Name = "Test Tee",
                Description = "A test T-shirt",
                ImageUrl = "/images/test.jpg",
                Price = -10m
            };

            // Act
            var result = _validator.TestValidate(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Price);
        }

        [Fact]
        public void Validate_PopularityScoreOutOfRange_ShouldHaveError()
        {
            // Arrange
            var request = new CreateProductRequestDto
            {
                Name = "Test Tee",
                Description = "A test T-shirt",
                ImageUrl = "/images/test.jpg",
                Price = 29.99m,
                PopularityScore = 150
            };

            // Act
            var result = _validator.TestValidate(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PopularityScore);
        }
    }
}
