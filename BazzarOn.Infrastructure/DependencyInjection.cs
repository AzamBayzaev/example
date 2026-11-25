using BazzarOn.Infrastructure.BackgroundServices;
using BazzarOn.Infrastructure.Emailing;
using BazzarOn.Infrastructure.Identity;
using BazzarOn.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BazzarOn.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddPersistence(configuration);
        services.AddIdentityServices();
        services.AddEmailServices(configuration);

        services.AddHostedService<SoftDeleteCleanupService>();

        return services;
    }
}