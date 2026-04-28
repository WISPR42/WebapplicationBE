using MediatR;
using WaveTShirtDigitSell.DTO.Models.Shared;

namespace WaveTShirtDigitSell.Commands.Product
{
    /// <summary>
    /// Command to delete (soft-delete) a product.
    /// </summary>
    public class DeleteProductCommand : IRequest<Result<bool>>
    {
        public int ProductId { get; protected set; }
        public string DeletedBy { get; protected set; }
    }
}
