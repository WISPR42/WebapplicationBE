using AutoMapper;
using WaveTShirtDigitSell.Commands.Product;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.Queries.Product;

namespace WaveTShirtDigitSell.AutoMapper.Product
{
    /// <summary>
    /// AutoMapper profile for mapping Product DTOs to Commands and Queries.
    /// </summary>
    public class ProductAppServiceMapper : Profile
    {
        /// <summary>
        /// Initializes mappings between Product DTOs and Commands/Queries.
        /// </summary>
        public ProductAppServiceMapper()
        {
            CreateMap<CreateProductRequestDto, CreateProductCommand>()
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.UserId));

            CreateMap<UpdateProductRequestDto, UpdateProductCommand>()
                .ForMember(dest => dest.ModifiedBy, opt => opt.MapFrom(src => src.UserId));

            CreateMap<GetProductsFilterDto, GetAllProductsQuery>();
        }
    }
}
