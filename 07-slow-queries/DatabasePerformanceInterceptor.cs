using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Project.Application.Interfaces;

namespace Project.Infrastructure.Interceptors;

/// <summary>
/// Writes every slow query to the log, from all databases. A query that is fast with a hundred rows
/// can become slow with a hundred thousand, and I want to see it before users complain.
/// </summary>
public class DatabasePerformanceInterceptor(
    ILoggingService logger) : DbCommandInterceptor
{
    private const int SlowQueryThresholdMs = 1000; // 1 second
    private const int CriticalQueryThresholdMs = 2000; // 2 seconds

    public override async ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        LogQueryPerformance(command, eventData);
        return await base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }

    // The same for NonQueryExecuted and ScalarExecuted, and for the versions that are not async.

    private void LogQueryPerformance(
        DbCommand command,
        CommandExecutedEventData eventData)
    {
        var duration = eventData.Duration.TotalMilliseconds;

        if (duration < SlowQueryThresholdMs)
        {
            return; // Fast query, no need to log
        }

        var sql = command.CommandText;
        var databaseName = eventData.Context?.GetType().Name;

        // EF lists all columns first, so a shorter limit would cut off the WHERE part.
        var shortSql = sql.Length > 1000
            ? string.Concat(sql.AsSpan(0, 1000), "...")
            : sql;

        if (duration > CriticalQueryThresholdMs)
        {
            logger.Error("Critical database query detected", new
            {
                Database = databaseName,
                DurationMs = duration,
                SQL = shortSql
            });
            return;
        }

        logger.Warning("Slow database query detected", new
        {
            Database = databaseName,
            DurationMs = duration,
            SQL = shortSql
        });
    }
}
