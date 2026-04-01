namespace EduTSAdmin.Models;

/// <summary>
/// Persisted, user-configurable application settings.
/// Serialized to/from <c>appsettings.json</c> by <see cref="Services.SettingsService"/>.
/// </summary>
public sealed class AppSettings
{
    // ─── Database ────────────────────────────────────────────────────────────

    /// <summary>
    /// ADO.NET connection string for the target MS SQL Server Express instance.
    /// Example (Windows Auth): Server=.\SQLEXPRESS;Database=EduDB;Trusted_Connection=True;TrustServerCertificate=True;
    /// Example (SQL Auth):     Server=192.168.1.10\SQLEXPRESS;Database=EduDB;User Id=sa;Password=***;TrustServerCertificate=True;
    /// </summary>
    public string ConnectionString { get; set; } =
        @"Server=.\SQLEXPRESS;Database=EduDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // ─── Backup ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Local or UNC path to the directory where .bak files are stored.
    /// IMPORTANT: The SQL Server service account must have WRITE access to this path.
    /// On Linux with SQL Server, use a path like /var/opt/mssql/backup/.
    /// </summary>
    public string BackupDirectory { get; set; } = @"C:\Backups\EduTSAdmin";

    // ─── UI ──────────────────────────────────────────────────────────────────

    /// <summary>
    /// UI language code. Supported values: "ru" (Russian), "en" (English).
    /// </summary>
    public string Language { get; set; } = "ru";

    /// <summary>
    /// UI theme name. Supported values: "Light", "Dark".
    /// </summary>
    public string Theme { get; set; } = "Dark";
}
