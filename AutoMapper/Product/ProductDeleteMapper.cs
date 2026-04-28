using AutoMapper;
using WaveTShirtDigitSell.Commands.Product;
using WaveTShirtDigitSell.DTO.Models.Product;

namespace WaveTShirtDigitSell.AutoMapper.Product
{
    /// <summary>
    /// AutoMapper profile for mapping Delete Product DTOs to Commands.
    /// </summary>
    public class ProductDeleteMapper : Profile
    {
        /// <summary>
        /// Initializes mappings for delete product operations.
        /// </summary>
        public ProductDeleteMapper()
        {
            CreateMap<DeleteProductRequestDto, DeleteProductCommand>()
                .ForMember(dest => dest.DeletedBy, opt => opt.MapFrom(src => src.UserId));
        }
    }
}
