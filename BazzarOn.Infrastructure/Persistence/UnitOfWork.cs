using BazzarOn.Application.Users.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BazzarOn.Infrastructure.Persistence;

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly BazzarOnDbContext _context;

    public UnitOfWork(BazzarOnDbContext context) => _context = context;

    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<Task<T>> action,
        CancellationToken cancellationToken = default)
    {
        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var result = await action();
                await transaction.CommitAsync(cancellationToken);
                return result;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }
}