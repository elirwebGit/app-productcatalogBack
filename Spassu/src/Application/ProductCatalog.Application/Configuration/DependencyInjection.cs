using Microsoft.Extensions.DependencyInjection;
using ProductCatalog.Application.Handler;

namespace ProductCatalog.Application.Configuration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddScoped<CreateProductCommandHandler>();
            services.AddScoped<UpdateProductCommandHandler>();
            services.AddScoped<DeleteProductCommandHandler>();

            services.AddScoped<GetProductsQueryHandler>();
            services.AddScoped<GetProductByIdQueryHandler>();

            return services;
        }
    }
}