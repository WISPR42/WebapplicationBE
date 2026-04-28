using AutoMapper;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.Entities.Product;

namespace WaveTShirtDigitSell.AutoMapper.Product
{
    /// <summary>
    /// AutoMapper profile for mapping Product Domain Models to Response DTOs.
    /// </summary>
    public class ProductQueryMapper : Profile
    {
        /// <summary>
        /// Initializes mappings between Product Domain Models and Response DTOs.
        /// </summary>
        public ProductQueryMapper()
        {
            CreateMap<ProductModel, ProductResponseDto>()
                .ForMember(dest => dest.AvailableSizes, opt => opt.MapFrom(src => GetAvailableSizes(src)));
        }

        /// <summary>
        /// Builds the list of available sizes from the size availability flags.
        /// </summary>
        /// <param name="product">The product model.</param>
        /// <returns>A list of available size strings.</returns>
        private static List<string> GetAvailableSizes(ProductModel product)
        {
            var sizes = new List<string>();

            if (product.IsSizeSmallAvailable)
            {
                sizes.Add("S");
            }

            if (product.IsSizeMediumAvailable)
            {
                sizes.Add("M");
            }

            if (product.IsSizeLargeAvailable)
            {
                sizes.Add("L");
            }

            return sizes;
        }
    }
}
