using AutoMapper;
using WaveTShirtDigitSell.Commands.Product;
using WaveTShirtDigitSell.Entities.Product;

namespace WaveTShirtDigitSell.AutoMapper.Product
{
    /// <summary>
    /// AutoMapper profile for mapping Product Commands to Domain Models.
    /// </summary>
    public class ProductCommandMapper : Profile
    {
        /// <summary>
        /// Initializes mappings between Product Commands and Domain Models.
        /// </summary>
        public ProductCommandMapper()
        {
            CreateMap<CreateProductCommand, ProductModel>()
                .ForMember(dest => dest.ProductId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore());

            CreateMap<UpdateProductCommand, ProductModel>()
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore());
        }
    }
}
