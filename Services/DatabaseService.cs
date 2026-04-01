using System.Data;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using EduTSAdmin.Models;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace EduTSAdmin.Services;

/// <summary>
/// Implements <see cref="IDatabaseService"/> using <c>Microsoft.Data.SqlClient</c>,
/// the official cross-platform SQL Server driver that works on both Windows and Linux.
/// </summary>
/// <remarks>
/// This service executes raw SQL strings provided by callers.
/// Input validation is the caller's responsibility — this service is
/// intentionally open because the SQL Query page is restricted to admins only.
/// </remarks>
public sealed class DatabaseService : IDatabaseService
{
    private readonly ISettingsService _settings;

    public DatabaseService(ISettingsService settings) => _settings = settings;

    // Read the connection string fresh on every call so that changes made via
    // the Settings page take effect without restarting the application.
    private string ConnectionString => _settings.Load().ConnectionString;

    // ─── IDatabaseService ─────────────────────────────────────────────────────

    /// <inheritdoc />
    public async Task<bool> TestConnectionAsync(
        string connectionString, CancellationToken ct = default)
    {
        try
        {
            await using var conn = new SqlConnection(connectionString);
            await conn.OpenAsync(ct).ConfigureAwait(false);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<QueryResult> ExecuteQueryAsync(
        string sql, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync(ct).ConfigureAwait(false);

            await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 120 };

            // SqlDataAdapter.Fill() has no true async variant in ADO.NET;
            // the blocking call is acceptable here since it runs on a thread-pool thread.
            using var adapter = new SqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);

            sw.Stop();
            return QueryResult.Success(table, sw.Elapsed);
        }
        catch (Exception ex)
        {
            sw.Stop();
            return QueryResult.Failure(ex.Message, sw.Elapsed);
        }
    }

    /// <inheritdoc />
    public async Task<QueryResult> ExecuteNonQueryAsync(
        string sql, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync(ct).ConfigureAwait(false);

            await using var cmd = new SqlCommand(sql, conn)
            {
                // 30-minute timeout: BACKUP/RESTORE can be slow for large databases
                CommandTimeout = 1800
            };

            var rows = await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
            sw.Stop();
            return QueryResult.Success(rows, sw.Elapsed);
        }
        catch (Exception ex)
        {
            sw.Stop();
            return QueryResult.Failure(ex.Message, sw.Elapsed);
        }
    }
}
