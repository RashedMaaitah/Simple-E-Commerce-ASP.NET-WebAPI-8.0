using E_Commerce.Application.Interfaces;
using E_Commerce.Infrastructure.Persistence;
using E_Commerce.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure;

/// <summary>
/// Add Infrastructure services to the container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
                   options.UseNpgsql(
                       configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICartRepository, CartRepository>();


        return services;
    }
}
