using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Services;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ambev.DeveloperEvaluation.ORM.Extensions;

/// <summary>
/// Extension methods for registering ORM services
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds ORM services to the service collection
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="configuration">The configuration</param>
    /// <returns>The service collection</returns>
    public static IServiceCollection AddOrmServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Registrar contexto do banco de dados
        services.AddDbContext<DefaultContext>(options =>
        {
            // Para desenvolvimento, usar banco em memória
            options.UseInMemoryDatabase("SalesDatabase");

            // Para produção, usar PostgreSQL (descomente as linhas abaixo)
            // var connectionString = configuration.GetConnectionString("DefaultConnection");
            // options.UseNpgsql(connectionString);
        });

        // Registrar repositórios
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISaleRepository, SaleRepository>();
        services.AddScoped<SaleItemRepository>();

        // Registrar Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Registrar serviços de domínio
        services.AddScoped<ISaleDiscountService, SaleDiscountService>();
        services.AddScoped<ISaleService, SaleService>();

        // Registrar serviço de eventos
        services.AddScoped<ISaleEventService, SaleEventService>();

        // Registrar serviço de seed data
        services.AddScoped<SeedDataService>();

        return services;
    }

    /// <summary>
    /// Seeds the database with initial test data
    /// </summary>
    /// <param name="serviceProvider">The service provider</param>
    /// <returns>A task that represents the seeding operation</returns>
    public static async Task SeedDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var seedService = scope.ServiceProvider.GetRequiredService<SeedDataService>();
        await seedService.SeedAsync();
    }
}
