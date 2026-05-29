using API.Business.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace API.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, Services.CategoryService>();
        services.AddScoped<IProductService, Services.ProductService>();
        return services;
    }
}
