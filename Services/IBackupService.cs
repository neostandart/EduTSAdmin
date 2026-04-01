using EduTSAdmin.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EduTSAdmin.Services;

/// <summary>
/// Contract for MS SQL Server database backup management.
/// </summary>
public interface IBackupService
{
    /// <summary>
    /// Returns all .bak files in the configured backup directory,
    /// sorted by creation date descending (newest first).
    /// </summary>
    Task<IReadOnlyList<BackupItem>> GetBackupsAsync(CancellationToken ct = default);

    /// <summary>
    /// Creates a compressed full backup of <paramref name="databaseName"/>
    /// in the configured backup directory.
    /// </summary>
    Task<BackupItem> CreateBackupAsync(string databaseName, CancellationToken ct = default);

    /// <summary>Deletes the .bak file represented by <paramref name="item"/>.</summary>
    Task DeleteBackupAsync(BackupItem item, CancellationToken ct = default);

    /// <summary>
    /// Restores <paramref name="databaseName"/> from the specified backup file.
    /// All active connections to the database are forcefully closed before restore.
    /// </summary>
    Task RestoreBackupAsync(BackupItem item, string databaseName, CancellationToken ct = default);
}
