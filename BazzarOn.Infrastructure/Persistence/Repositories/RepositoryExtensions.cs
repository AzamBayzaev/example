using BazzarOn.Application.Users.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace BazzarOn.Infrastructure.Persistence.Repositories;

internal static class RepositoryExtensions
{
    internal static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}