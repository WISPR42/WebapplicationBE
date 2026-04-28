using FluentValidation;
using WaveTShirtDigitSell.DTO.Models.Product;

namespace WaveTShirtDigitSell.Validators.Product
{
    /// <summary>
    /// Validator for UpdateProductRequestDto.
    /// </summary>
    public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequestDto>
    {
        /// <summary>
        /// Initializes validation rules for updating a product.
        /// </summary>
        public UpdateProductRequestValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Product ID must be a positive integer.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(200).WithMessage("Product name must not exceed 200 characters.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Product description is required.")
                .MaximumLength(2000).WithMessage("Product description must not exceed 2000 characters.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Product image URL is required.")
                .MaximumLength(500).WithMessage("Image URL must not exceed 500 characters.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero.")
                .LessThanOrEqualTo(9999.99m).WithMessage("Price must not exceed 9999.99.");

            RuleFor(x => x.PopularityScore)
                .InclusiveBetween(0, 100).WithMessage("Popularity score must be between 0 and 100.");
        }
    }
}
