using System.Data;
using System.Threading;
using System.Threading.Tasks;
using EduTSAdmin.Models;

namespace EduTSAdmin.Services;

/// <summary>
/// Contract for executing SQL against the configured MS SQL Server instance.
/// </summary>
public interface IDatabaseService
{
    /// <summary>
    /// Opens a connection using the provided connection string.
    /// Returns true on success, false if the connection cannot be established.
    /// </summary>
    Task<bool> TestConnectionAsync(string connectionString, CancellationToken ct = default);

    /// <summary>
    /// Executes a SELECT query and returns results as a <see cref="DataTable"/>.
    /// </summary>
    Task<QueryResult> ExecuteQueryAsync(string sql, CancellationToken ct = default);

    /// <summary>
    /// Executes a non-query command (INSERT/UPDATE/DELETE/DDL/BACKUP/RESTORE).
    /// Returns the number of rows affected.
    /// </summary>
    Task<QueryResult> ExecuteNonQueryAsync(string sql, CancellationToken ct = default);
}
