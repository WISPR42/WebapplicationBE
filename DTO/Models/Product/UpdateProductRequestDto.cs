using WaveTShirtDigitSell.DTO.Models.Shared;

namespace WaveTShirtDigitSell.DTO.Models.Product
{
    /// <summary>
    /// Request DTO for updating an existing product.
    /// </summary>
    public class UpdateProductRequestDto : BaseUserDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public bool IsSizeSmallAvailable { get; set; }
        public bool IsSizeMediumAvailable { get; set; }
        public bool IsSizeLargeAvailable { get; set; }
        public int PopularityScore { get; set; }
    }
}
