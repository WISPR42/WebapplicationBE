using FluentValidation;
using WaveTShirtDigitSell.DTO.Models.Product;

namespace WaveTShirtDigitSell.Validators.Product
{
    /// <summary>
    /// Validator for GetProductsFilterDto.
    /// Validates filter inputs on the landing page.
    /// </summary>
    public class GetProductsFilterValidator : AbstractValidator<GetProductsFilterDto>
    {
        /// <summary>
        /// Initializes validation rules for product filter parameters.
        /// </summary>
        public GetProductsFilterValidator()
        {
            RuleFor(x => x.MinPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinPrice.HasValue)
                .WithMessage("Minimum price must be zero or greater.");

            RuleFor(x => x.MaxPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxPrice.HasValue)
                .WithMessage("Maximum price must be zero or greater.");

            RuleFor(x => x)
                .Must(x => !x.MinPrice.HasValue || !x.MaxPrice.HasValue || x.MinPrice <= x.MaxPrice)
                .WithMessage("Minimum price must be less than or equal to maximum price.");

            RuleFor(x => x.SortByPrice)
                .Must(x => string.IsNullOrWhiteSpace(x) || x.ToLowerInvariant() == "asc" || x.ToLowerInvariant() == "desc")
                .When(x => !string.IsNullOrWhiteSpace(x.SortByPrice))
                .WithMessage("Sort by price must be 'asc' or 'desc'.");

            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Page number must be at least 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");
        }
    }
}
