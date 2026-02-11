using E_Commerce.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Persistence;

public sealed class UnitOfWork(
    AppDbContext context,
    ILogger<UnitOfWork> logger) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var changes = await context.SaveChangesAsync(cancellationToken);
            logger.LogDebug("Saved {ChangeCount} changes to database", changes);
            return changes;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while saving changes to database");
            throw;
        }
    }
}
