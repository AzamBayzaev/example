using BazzarOn.Application.Users.Interfaces;
using BazzarOn.Infrastructure.Persistence.Repositories;
using BazzarOn.Infrastructure.Persistence.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BazzarOn.Infrastructure.Persistence;

internal static class PersistenceExtensions
{
    internal static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? throw new InvalidOperationException(
                                   "Строка подключения 'DefaultConnection' не найдена в конфигурации.");

        services.AddDbContext<BazzarOnDbContext>(options => options.UseNpgsql(connectionString, 
            b => b.MigrationsAssembly(typeof(BazzarOnDbContext).Assembly.FullName)));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddRepositories();
        services.AddDatabaseSeeders();
        services.AddScoped<DatabaseInitializer>();

        return services;
    }
}