using System.Linq.Expressions;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.Services.Helpers;

/// <summary>
/// Utility class for applying Sort and Pagination to IQueryable.
/// Business logic lives here, not in repositories or controllers.
/// </summary>
public static class QueryHelper
{
    /// <summary>
    /// Apply sorting to a queryable from a sort string like "fullName,-dateOfBirth".
    /// </summary>
    public static IQueryable<T> ApplySort<T>(IQueryable<T> query, string? sort)
    {
        if (string.IsNullOrWhiteSpace(sort)) return query;

        var fields = sort.Split(',', StringSplitOptions.RemoveEmptyEntries);
        IOrderedQueryable<T>? ordered = null;

        foreach (var field in fields)
        {
            var trimmed    = field.Trim();
            var descending = trimmed.StartsWith('-');
            var propName   = descending ? trimmed[1..] : trimmed;

            // Build dynamic expression: x => x.PropertyName
            var param = Expression.Parameter(typeof(T), "x");
            var prop  = typeof(T).GetProperties()
                .FirstOrDefault(p => string.Equals(p.Name, propName, StringComparison.OrdinalIgnoreCase));

            if (prop is null) continue;

            var body   = Expression.Property(param, prop);
            var lambda = Expression.Lambda(body, param);

            var methodName = ordered is null
                ? (descending ? "OrderByDescending" : "OrderBy")
                : (descending ? "ThenByDescending"  : "ThenBy");

            var method = typeof(Queryable).GetMethods()
                .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(T), prop.PropertyType);

            var result = method.Invoke(null, new object[] { ordered ?? (object)query, lambda });
            ordered = (IOrderedQueryable<T>)result!;
        }

        return ordered ?? query;
    }

    /// <summary>
    /// Apply pagination and return both the page items and pagination metadata.
    /// </summary>
    public static async Task<PagedResponse<T>> ApplyPagingAsync<T>(
        IQueryable<T> query,
        BaseQueryRequest request,
        Func<IQueryable<T>, Task<int>>  countAsync,
        Func<IQueryable<T>, Task<List<T>>> toListAsync)
    {
        var page     = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var total     = await countAsync(query);
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);

        var items = await toListAsync(query.Skip((page - 1) * pageSize).Take(pageSize));

        return new PagedResponse<T>
        {
            Items = items,
            Pagination = new PaginationMetadata
            {
                Page       = page,
                PageSize   = pageSize,
                TotalItems = total,
                TotalPages = totalPages
            }
        };
    }
}
