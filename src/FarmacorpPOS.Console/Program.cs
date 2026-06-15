using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using FarmacorpPOS.Infrastructure;
using FarmacorpPOS.Persistence.Context;
using FarmacorpPOS.Console.Menu;
using FarmacorpPOS.Application.Services;
using FarmacorpPOS.Application.Strategies;

var services = new ServiceCollection();

services.AddInfrastructure();

services.AddScoped<MainMenu>();
services.AddScoped<ProductService>();
services.AddScoped<CategoryService>();
services.AddScoped<BarcodeService>();
services.AddScoped<SaleService>();
services.AddSingleton<BusinessRuleContext>();

var provider = services.BuildServiceProvider();

using (var scope = provider.CreateScope())

{

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.Migrate();

}

var menu = provider.GetRequiredService<MainMenu>();

await menu.ShowAsync();