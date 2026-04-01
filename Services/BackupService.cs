using EduTSAdmin.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EduTSAdmin.Services;

/// <summary>
/// Implements <see cref="IBackupService"/> by issuing T-SQL BACKUP/RESTORE commands
/// via <see cref="IDatabaseService"/> and managing .bak files on the local filesystem.
/// </summary>
/// <remarks>
/// IMPORTANT — SQL Server service account permissions:
///   Windows: MSSQL$SQLEXPRESS must have READ+WRITE on the backup directory.
///   Linux:   The 'mssql' user must have READ+WRITE on the backup directory.
///
/// For RESTORE operations, all active connections to the target database are
/// forcefully closed via SET SINGLE_USER before executing RESTORE DATABASE.
/// </remarks>
public sealed class BackupService : IBackupService
{
    private readonly IDatabaseService _db;
    private readonly ISettingsService _settings;

    public BackupService(IDatabaseService db, ISettingsService settings)
    {
        _db = db;
        _settings = settings;
    }

    // ─── IBackupService ───────────────────────────────────────────────────────

    /// <inheritdoc />
    public Task<IReadOnlyList<BackupItem>> GetBackupsAsync(CancellationToken ct = default)
    {
        var dir = _settings.Load().BackupDirectory;

        if (!Directory.Exists(dir))
            return Task.FromResult<IReadOnlyList<BackupItem>>(Array.Empty<BackupItem>());

        var items = Directory.EnumerateFiles(dir, "*.bak")
            .Select(path =>
            {
                var info = new FileInfo(path);
                return new BackupItem
                {
                    Name      = info.Name,
                    FilePath  = path,
                    CreatedAt = info.CreationTimeUtc,
                    SizeMb    = Math.Round(info.Length / 1_048_576.0, 2)
                };
            })
            .OrderByDescending(b => b.CreatedAt)
            .ToList<BackupItem>();

        return Task.FromResult<IReadOnlyList<BackupItem>>(items);
    }

    /// <inheritdoc />
    public async Task<BackupItem> CreateBackupAsync(
        string databaseName, CancellationToken ct = default)
    {
        var settings = _settings.Load();
        Directory.CreateDirectory(settings.BackupDirectory); // Ensure directory exists

        // Timestamped filename prevents overwriting previous backups
        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        var fileName  = $"{databaseName}_{timestamp}.bak";
        var filePath  = Path.Combine(settings.BackupDirectory, fileName);

        // T-SQL BACKUP DATABASE with compression and progress stats.
        // Note: single-quotes in the path are escaped by EscapeSql().
        //var sql = $"""
        //    BACKUP DATABASE [{databaseName}]
        //    TO DISK = N'{EscapeSql(filePath)}'
        //    WITH COMPRESSION, STATS = 10,
        //         NAME = N'{databaseName}_{timestamp}';
        //    """;

        string sql = $@"
        BACKUP DATABASE [{databaseName}] 
        TO DISK = '{EscapeSql(filePath)}' 
        WITH FORMAT, INIT, NAME = 'Full Backup of {databaseName}';";

        var result = await _db.ExecuteNonQueryAsync(sql, ct).ConfigureAwait(false);

        if (!result.IsSuccess)
            throw new InvalidOperationException($"Backup failed: {result.ErrorMessage}");

        var info = new FileInfo(filePath);
        return new BackupItem
        {
            Name      = fileName,
            FilePath  = filePath,
            CreatedAt = info.CreationTimeUtc,
            SizeMb    = Math.Round(info.Length / 1_048_576.0, 2)
        };
    }

    /// <inheritdoc />
    public Task DeleteBackupAsync(BackupItem item, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (File.Exists(item.FilePath))
            File.Delete(item.FilePath);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task RestoreBackupAsync(
        BackupItem item, string databaseName, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        // Steps:
        // 1. Switch to master to avoid "can't restore currently in use" errors.
        // 2. SET SINGLE_USER terminates all active connections immediately.
        // 3. RESTORE DATABASE … WITH REPLACE overwrites the existing database.
        // 4. WITH RECOVERY makes the database accessible (not in norecovery standby).
        // 5. SET MULTI_USER re-opens the database to all connections.
        var sql = $"""
            USE [master];
            ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
            RESTORE DATABASE [{databaseName}]
            FROM DISK = N'{EscapeSql(item.FilePath)}'
            WITH REPLACE, RECOVERY, STATS = 10;
            ALTER DATABASE [{databaseName}] SET MULTI_USER;
            """;

        var result = await _db.ExecuteNonQueryAsync(sql, ct).ConfigureAwait(false);

        if (!result.IsSuccess)
            throw new InvalidOperationException($"Restore failed: {result.ErrorMessage}");
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Escapes single-quotes in a string for safe embedding in T-SQL string literals.
    /// Suitable only for controlled inputs (file paths, not arbitrary user text).
    /// For user-supplied data always use SqlParameter instead.
    /// </summary>
    private static string EscapeSql(string value) => value.Replace("'", "''");
}
