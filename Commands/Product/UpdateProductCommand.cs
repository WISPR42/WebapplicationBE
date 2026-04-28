using MediatR;
using WaveTShirtDigitSell.DTO.Models.Shared;

namespace WaveTShirtDigitSell.Commands.Product
{
    /// <summary>
    /// Command to update an existing T-shirt product.
    /// </summary>
    public class UpdateProductCommand : IRequest<Result<int>>
    {
        public int ProductId { get; protected set; }
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public string ImageUrl { get; protected set; }
        public decimal Price { get; protected set; }
        public bool IsSizeSmallAvailable { get; protected set; }
        public bool IsSizeMediumAvailable { get; protected set; }
        public bool IsSizeLargeAvailable { get; protected set; }
        public int PopularityScore { get; protected set; }
        public string ModifiedBy { get; protected set; }
    }
}
