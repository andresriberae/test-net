using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using FarmacorpPOS.Application.Interfaces;
using FarmacorpPOS.Infrastructure.Repositories;
using FarmacorpPOS.Infrastructure.UnitOfWorks;
using FarmacorpPOS.Persistence.Context;

using FarmacorpPOS.Application.Services;

namespace FarmacorpPOS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer("Server=.\\SQLEXPRESS;Database=FarmacorpPOSDb;Trusted_Connection=True;TrustServerCertificate=True;"));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IBarcodeRepository, BarcodeRepository>();
        services.AddScoped<ISaleRepository, SaleRepository>();

        services.AddScoped<ProductService>();
        services.AddScoped<SaleService>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}