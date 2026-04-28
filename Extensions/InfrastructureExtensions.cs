using WaveTShirtDigitSell.Infrastructure.Contracts;
using WaveTShirtDigitSell.Infrastructure.Repositories;

namespace WaveTShirtDigitSell.Extensions
{
    /// <summary>
    /// Extension methods for registering infrastructure services in DI.
    /// </summary>
    public static class InfrastructureExtensions
    {
        /// <summary>
        /// Registers all infrastructure services (repositories).
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<IProductRepository, ProductRepository>();
            return services;
        }
    }
}
