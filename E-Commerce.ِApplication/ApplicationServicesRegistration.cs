using E_Commerce.Application.Services;
using E_Commerce.Application.Contracts;
using Microsoft.Extensions.DependencyInjection;
using E_Commerce.Application;
namespace E_Commerce.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(ApplicationServicesRegistration).Assembly);

            services.AddScoped<IProductService, ProductService>();

            return services;
        }
    }
}