using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Siniestros.Application.Abstractions.Persistence;
using Siniestros.Infrastructure.Persistence;
using Siniestros.Infrastructure.Repositories;

namespace Siniestros.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            // fallback: crea un sqlite local si no está en appsettings
            connectionString = "Data Source=siniestros.db";
        }

        services.AddDbContext<SiniestrosDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<ISiniestrosReadDbContext>(sp =>
            sp.GetRequiredService<SiniestrosDbContext>());

        // Repositorio
        services.AddScoped<ISiniestroRepository, SiniestroRepository>();

        return services;
    }
}
