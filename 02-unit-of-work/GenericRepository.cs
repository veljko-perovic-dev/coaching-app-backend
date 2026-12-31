using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Project.Application.Interfaces.Repositories;
using Project.Application.Models.Pagination;
using Project.Infrastructure.Extensions;

namespace Project.Infrastructure.Repositories;

/// <summary>
/// The queries that every entity needs: filter, include, projection and paging.
/// It never saves by itself, the unit of work decides when.
/// Errors are not caught here. GlobalExceptionHandler logs each one once, with the request it came from.
/// </summary>
public class GenericRepository<T>(DbContext context) : IGenericRepository<T> where T : class
{
    protected readonly DbContext _context = context;
    protected readonly DbSet<T> _dbSet = context.Set<T>();

    public async ValueTask<T?> GetByIdAsync<TId>(TId id, CancellationToken ct = default)
    {
        return await _dbSet.FindAsync([id], ct);
    }

    public async Task<List<TProjection>> GetAsync<TProjection>(
        Expression<Func<T, TProjection>>? projection = null,
        Expression<Func<T, bool>>? where = null,
        Func<IQueryable<T>, IQueryable<T>>? include = null,
        Expression<Func<T, object>>? orderBy = null,
        bool? descending = null,
        CancellationToken ct = default)
    {
        var query = _dbSet.AsQueryable();
        if (include is not null) query = include(query);
        if (where is not null) query = query.Where(where);

        if (orderBy is not null)
        {
            query = descending == true ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);
        }

        if (projection == null)
        {
            if (typeof(TProjection) != typeof(T))
            {
                throw new InvalidOperationException($"When {nameof(projection)} is null, {typeof(TProjection)} must be {typeof(T)}");
            }

            var typedQuery = (IQueryable<TProjection>)(object)query;
            return await typedQuery.ToListAsync(ct);
        }

        return await query.Select(projection).ToListAsync(ct);
    }

    public async Task<PagedList<Tprojection>> GetPagedProjection<Tprojection>(
        PagingInfo pagingInfo,
        Expression<Func<T, Tprojection>> projection,
        Expression<Func<T, bool>>? where = null,
        string defaultSortColumn = "Id",
        Func<IQueryable<T>, IQueryable<T>>? include = null,
        bool searchProjection = true,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(pagingInfo);
        ArgumentNullException.ThrowIfNull(projection);
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (where is not null) query = query.Where(where);

        if (!searchProjection)
        {
            query = query.ApplyGlobalSearchFilter(pagingInfo.GlobalSearch);
        }

        if (include is not null) query = include(query);

        var projectedQuery = query.Select(projection);

        return await projectedQuery.ApplyPagingAndFilteringAsync(
            pagingInfo,
            defaultSortColumn,
            searchProjection,
            ct
        );
    }

    public T Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Add(entity);
        return entity;
    }

    public T Remove(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Remove(entity);
        return entity;
    }

    // The other methods are smaller versions of these and are left out here.
}
