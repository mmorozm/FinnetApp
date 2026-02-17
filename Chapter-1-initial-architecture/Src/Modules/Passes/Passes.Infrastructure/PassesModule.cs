namespace EvolutionaryArchitecture.Passes.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Passes.Application;

public static class PassesModule
{
    public static IServiceCollection AddPassesModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<PassesPersistence>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Passes")));

        services.AddHostedService<PassesMigrator>();

        services.AddScoped<IPassRepository, PassRepository>();
        services.AddScoped<IPassService, PassService>();

        return services;
    }
}
