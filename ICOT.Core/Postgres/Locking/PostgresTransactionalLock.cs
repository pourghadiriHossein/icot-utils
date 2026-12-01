using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ICOT.Core.Postgres.Locking;

/// <summary>
/// Derives deterministic 64-bit PostgreSQL advisory lock keys from string lock identifiers.
/// </summary>
public static class PostgresTransactionalLockKey
{
    public static long ComputeLockId(string lockKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lockKey);
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(lockKey));
        return BitConverter.ToInt64(hash, 0);
    }
}

/// <summary>
/// PostgreSQL <c>pg_advisory_xact_lock</c> implementation of <see cref="ITransactionalLock"/>
/// bound to a specific <typeparamref name="TContext"/>.
/// </summary>
public class PostgresTransactionalLock<TContext> : ITransactionalLock where TContext : DbContext
{
    private readonly TContext _context;

    public PostgresTransactionalLock(TContext context)
    {
        _context = context;
    }

    public Task ExecuteWithLockAsync(string lockKey, Func<CancellationToken, Task> action, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        return ExecuteWithLockAsync(
            lockKey,
            async ct =>
            {
                await action(ct);
                return true;
            },
            cancellationToken);
    }

    public async Task<TResult> ExecuteWithLockAsync<TResult>(string lockKey, Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lockKey);
        ArgumentNullException.ThrowIfNull(action);

        if (!_context.Database.IsRelational())
        {
            return await action(cancellationToken);
        }

        var lockId = PostgresTransactionalLockKey.ComputeLockId(lockKey);

        if (_context.Database.CurrentTransaction is not null)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock({lockId})",
                cancellationToken);
            return await action(cancellationToken);
        }

        var strategy = _context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"SELECT pg_advisory_xact_lock({lockId})",
                    cancellationToken);

                var result = await action(cancellationToken);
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

    public static long ComputeLockId(string lockKey) => PostgresTransactionalLockKey.ComputeLockId(lockKey);
}
