using MediatR;
using WaveTShirtDigitSell.Commands.Product;
using WaveTShirtDigitSell.DTO.Models.Shared;
using WaveTShirtDigitSell.DTO.Models.Product;

namespace WaveTShirtDigitSell.Extensions
{
    /// <summary>
    /// Extension methods for registering command handlers in DI.
    /// </summary>
    public static class CommandExtensions
    {
        /// <summary>
        /// Registers all command handlers.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddCommandHandlers(this IServiceCollection services)
        {
            services.AddScoped<IRequestHandler<CreateProductCommand, Result<int>>, CreateProductCommandHandler>();
            services.AddScoped<IRequestHandler<UpdateProductCommand, Result<int>>, UpdateProductCommandHandler>();
            services.AddScoped<IRequestHandler<DeleteProductCommand, Result<bool>>, DeleteProductCommandHandler>();
            return services;
        }
    }
}
