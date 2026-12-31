using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Project.Application.Interfaces.Repositories;
using Project.Domain.Exceptions;
using Project.Infrastructure.Configurations;
using Npgsql;

namespace Project.Infrastructure.UnitsOfWork.Generic;

/// <summary>
/// Saving and transactions, the same for both databases. There is only an async version of everything,
/// because the audit fields are filled in SaveChangesAsync and a second way to save would skip them.
/// </summary>
public abstract class UnitOfWork<TContext>(TContext context)
    : IUnitOfWork where TContext : DbContext
{
    protected readonly TContext _context = context;
    private IDbContextTransaction? _transaction;

    public virtual async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.ExclusionViolation or PostgresErrorCodes.UniqueViolation
        } postgres)
        {
            // Not a bug: two requests wanted the same thing and the database let only the first one through.
            throw new ConflictException(
                postgres.ConstraintName == BookingConfiguration.NoOverlap
                    ? "This time is already booked."
                    : "This already exists.",
                ex);
        }
        catch (DbUpdateException ex)
        {
            throw new DataAccessException(DescribeFailedSave(ex), ex);
        }
    }

    public virtual async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(ct);
        return _transaction;
    }

    public virtual async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is null) return;

        try
        {
            await _transaction.CommitAsync(ct);
        }
        finally
        {
            await EndTransactionAsync();
        }
    }

    public virtual async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is null) return;

        try
        {
            await _transaction.RollbackAsync(ct);
        }
        finally
        {
            await EndTransactionAsync();
        }
    }

    // Without this, the next feature in the same request would get a transaction that is already finished.
    private async Task EndTransactionAsync()
    {
        await _transaction!.DisposeAsync();
        _transaction = null;
    }

    // EF often says only that saving failed. This adds which rows were being saved.
    private string DescribeFailedSave(DbUpdateException ex)
    {
        var rows = _context.ChangeTracker.Entries()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(entry =>
            {
                var keys = entry.Properties
                    .Where(property => property.Metadata.IsPrimaryKey())
                    .Select(property => $"{property.Metadata.Name}={property.CurrentValue}");

                return $"- {entry.Metadata.ClrType.Name} [{entry.State}] [{string.Join(", ", keys)}]";
            });

        return $"Saving failed: {ex.InnerException?.Message ?? ex.Message}\n{string.Join('\n', rows)}";
    }

    // The usual Dispose methods are left out here.
}

public class DataAccessException(string message, Exception innerException) : Exception(message, innerException);
