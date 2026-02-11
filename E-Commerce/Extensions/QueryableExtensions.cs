using E_Commerce.Application.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace E_Commerce.Extensions;

public static class QueryableExtensions
{
    /// <summary>
    /// Applies pagination to an IQueryable and returns a PagedResult.
    /// </summary>
    public static async Task<PagedResult<TDto>> ToPagedResultAsync<TEntity, TDto>(
        this IQueryable<TEntity> query,
        Expression<Func<TEntity, TDto>> selector,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
              .Skip((pageNumber - 1) * pageSize)
              .Take(pageSize)
              .Select(selector)
              .ToListAsync(cancellationToken);

        return PagedResult<TDto>.Create(items, totalCount, pageNumber, pageSize);
    }
}
