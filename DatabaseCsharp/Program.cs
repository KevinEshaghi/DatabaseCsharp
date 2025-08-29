using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using DatabaseCsharp;

namespace CSharpDatabase
{
    // 0.5 NUGET - bara på SOLUTION nivå
    // 1. Deppendency injection - struktur för "services", "context" - HOST (den som håller i DI )
    // 2. DBContext - Nuget package for Entity Framework Core
    internal class Program
    {
        static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            using var scope = host.Services.CreateScope();
            var app = scope.ServiceProvider.GetRequiredService<ShopApp>();
            app.Init();
            app.RunMenu();
        }

        static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    services.AddDbContext<ShopDbContext>();
                    //                    services.AddScoped<IOrderService, OrderService>();
                    services.AddScoped<ShopApp>();
                });

    }


}