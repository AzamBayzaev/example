using BazzarOn.Infrastructure.Persistence.Seeders.BlankData;
using BazzarOn.Infrastructure.Persistence.Seeders.DemoData;
using BazzarOn.Infrastructure.Persistence.Seeders.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace BazzarOn.Infrastructure.Persistence.Seeders;

public static class SeederExtensions
{
    public static IServiceCollection AddDatabaseSeeders(this IServiceCollection services)
    {
        services.AddScoped<IDatabaseSeeder, AdminDatabaseSeeder>();

        services.AddScoped<IDatabaseSeeder, UserDatabaseSeeder>();

        return services;
    }
}