namespace WaveTShirtDigitSell.DTO.Models.Product
{
    /// <summary>
    /// Response DTO for product data returned to clients.
    /// </summary>
    public class ProductResponseDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public bool IsSizeSmallAvailable { get; set; }
        public bool IsSizeMediumAvailable { get; set; }
        public bool IsSizeLargeAvailable { get; set; }
        public List<string> AvailableSizes { get; set; } = new List<string>();
        public int PopularityScore { get; set; }
    }
}
