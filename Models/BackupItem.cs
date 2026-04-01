using System;

namespace EduTSAdmin.Models;

/// <summary>
/// Represents a single database backup file discovered on the filesystem.
/// Instances are created by <see cref="Services.BackupService.GetBackupsAsync"/>.
/// </summary>
public sealed class BackupItem
{
    /// <summary>Display-friendly filename (without directory path).</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Full absolute path to the .bak file on disk.</summary>
    public string FilePath { get; init; } = string.Empty;

    /// <summary>File creation timestamp in UTC.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>File size in megabytes, rounded to 2 decimal places.</summary>
    public double SizeMb { get; init; }

    /// <summary>Formatted size for display in the DataGrid (e.g. "128.45 MB").</summary>
    public string SizeMbFormatted => $"{SizeMb:F2} MB";

    /// <summary>Local time representation of CreatedAt for display purposes.</summary>
    public DateTime CreatedAtLocal => CreatedAt.ToLocalTime();
}
