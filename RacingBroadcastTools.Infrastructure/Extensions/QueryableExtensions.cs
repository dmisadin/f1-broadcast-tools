using Microsoft.EntityFrameworkCore;

namespace RacingBroadcastTools.Infrastructure.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> TagWithSource<T>(
        this IQueryable<T> query,
        string serviceName,
        string methodName,
        string? variableName = null)
    {
        var tag = variableName is null
            ? $"{serviceName}.{methodName}"
            : $"{serviceName}.{methodName}:{variableName}";

        return query.TagWith(tag);
    }
}
