using MediatR;
using WaveTShirtDigitSell.DTO.Models.Shared;

namespace WaveTShirtDigitSell.Commands.Product
{
    /// <summary>
    /// Command to create a new T-shirt product.
    /// </summary>
    public class CreateProductCommand : IRequest<Result<int>>
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public string ImageUrl { get; protected set; }
        public decimal Price { get; protected set; }
        public bool IsSizeSmallAvailable { get; protected set; }
        public bool IsSizeMediumAvailable { get; protected set; }
        public bool IsSizeLargeAvailable { get; protected set; }
        public int PopularityScore { get; protected set; }
        public string CreatedBy { get; protected set; }
    }
}
