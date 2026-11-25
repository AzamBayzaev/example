using BazzarOn.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BazzarOn.Infrastructure.BackgroundServices;

public class SoftDeleteCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SoftDeleteCleanupService> _logger;

    public SoftDeleteCleanupService(
        IServiceProvider serviceProvider,
        ILogger<SoftDeleteCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupOldDeletedUsersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while background cleaning of obsolete users");
            }
            
            await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
        }
    }

    private async Task CleanupOldDeletedUsersAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BazzarOnDbContext>();
        
        var thresholdDate = DateTime.UtcNow.AddDays(-30);
        
        var ids = await dbContext.DomainUsers
            .IgnoreQueryFilters()
            .Where(x => x.IsDeleted && x.DeletedAt <= thresholdDate)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);
        
        if (ids.Count == 0) return;
        
        var deletedCount = await dbContext.Users
            .Where(x => ids.Contains(x.Id))
            .ExecuteDeleteAsync(cancellationToken);

        _logger.LogInformation("Background service removed {Count} users from the database (older than 30 days).", deletedCount);
    }
}