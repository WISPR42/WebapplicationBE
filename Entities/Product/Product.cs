namespace WaveTShirtDigitSell.Entities.Product
{
    /// <summary>
    /// Represents a T-shirt product in the catalog.
    /// </summary>
    public class ProductModel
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
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
