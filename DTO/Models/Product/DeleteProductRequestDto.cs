using WaveTShirtDigitSell.DTO.Models.Shared;

namespace WaveTShirtDigitSell.DTO.Models.Product
{
    /// <summary>
    /// Request DTO for deleting a product.
    /// </summary>
    public class DeleteProductRequestDto : BaseUserDto
    {
        public int ProductId { get; set; }
    }
}
