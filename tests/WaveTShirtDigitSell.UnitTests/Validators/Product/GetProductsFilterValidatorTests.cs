using FluentValidation.TestHelper;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.Validators.Product;
using Xunit;

namespace WaveTShirtDigitSell.UnitTests.Validators.Product
{
    public class GetProductsFilterValidatorTests
    {
        private readonly GetProductsFilterValidator _validator;

        public GetProductsFilterValidatorTests()
        {
            _validator = new GetProductsFilterValidator();
        }

        [Fact]
        public void Validate_DefaultFilter_ShouldNotHaveErrors()
        {
            // Arrange
            var filter = new GetProductsFilterDto();

            // Act
            var result = _validator.TestValidate(filter);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_NegativeMinPrice_ShouldHaveError()
        {
            // Arrange
            var filter = new GetProductsFilterDto { MinPrice = -5 };

            // Act
            var result = _validator.TestValidate(filter);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.MinPrice);
        }

        [Fact]
        public void Validate_MinPriceGreaterThanMaxPrice_ShouldHaveError()
        {
            // Arrange
            var filter = new GetProductsFilterDto { MinPrice = 50, MaxPrice = 20 };

            // Act
            var result = _validator.TestValidate(filter);

            // Assert
            result.ShouldHaveAnyValidationError();
        }

        [Fact]
        public void Validate_InvalidSortByPrice_ShouldHaveError()
        {
            // Arrange
            var filter = new GetProductsFilterDto { SortByPrice = "invalid" };

            // Act
            var result = _validator.TestValidate(filter);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.SortByPrice);
        }

        [Fact]
        public void Validate_ValidSortByPriceAsc_ShouldNotHaveError()
        {
            // Arrange
            var filter = new GetProductsFilterDto { SortByPrice = "asc" };

            // Act
            var result = _validator.TestValidate(filter);

            // Assert
            result.ShouldNotHaveValidationErrorFor(x => x.SortByPrice);
        }

        [Fact]
        public void Validate_ZeroPageNumber_ShouldHaveError()
        {
            // Arrange
            var filter = new GetProductsFilterDto { PageNumber = 0 };

            // Act
            var result = _validator.TestValidate(filter);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PageNumber);
        }

        [Fact]
        public void Validate_PageSizeExceedsMax_ShouldHaveError()
        {
            // Arrange
            var filter = new GetProductsFilterDto { PageSize = 200 };

            // Act
            var result = _validator.TestValidate(filter);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PageSize);
        }
    }
}
