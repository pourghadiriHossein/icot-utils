using System;
using System.Threading;
using System.Threading.Tasks;

namespace ICOT.Core.Postgres.Locking;

/// <summary>
/// Executes a database write operation inside a transaction guarded by a transaction-scoped advisory lock
/// (e.g. PostgreSQL <c>pg_advisory_xact_lock</c>) so concurrent writes in the same logical scope serialize
/// cleanly without unique-constraint collisions or PgBouncer transaction-pooling incompatibilities.
/// </summary>
public interface ITransactionalLock
{
    Task ExecuteWithLockAsync(string lockKey, Func<CancellationToken, Task> action, CancellationToken cancellationToken = default);
    Task<TResult> ExecuteWithLockAsync<TResult>(string lockKey, Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken = default);
}
