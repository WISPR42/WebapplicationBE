using MediatR;
using WaveTShirtDigitSell.DTO.Models.Product;
using WaveTShirtDigitSell.DTO.Models.Shared;
using WaveTShirtDigitSell.Queries.Product;

namespace WaveTShirtDigitSell.Extensions
{
    /// <summary>
    /// Extension methods for registering query handlers in DI.
    /// </summary>
    public static class QueryExtensions
    {
        /// <summary>
        /// Registers all query handlers.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddQueryHandlers(this IServiceCollection services)
        {
            services.AddScoped<IRequestHandler<GetAllProductsQuery, PagedResultDto<ProductResponseDto>>, GetAllProductsQueryHandler>();
            services.AddScoped<IRequestHandler<GetProductByIdQuery, ProductResponseDto>, GetProductByIdQueryHandler>();
            return services;
        }
    }
}
