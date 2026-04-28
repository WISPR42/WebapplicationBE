using WaveTShirtDigitSell.AppServices.Contracts.Product;
using WaveTShirtDigitSell.AppServices.Services.Product;

namespace WaveTShirtDigitSell.Extensions
{
    /// <summary>
    /// Extension methods for registering application services in DI.
    /// </summary>
    public static class AppServicesExtensions
    {
        /// <summary>
        /// Registers all application services.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddAppServices(this IServiceCollection services)
        {
            services.AddScoped<IProductAppService, ProductAppService>();
            return services;
        }
    }
}
