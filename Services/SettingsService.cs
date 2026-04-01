using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using EduTSAdmin.Models;

namespace EduTSAdmin.Services;

/// <summary>
/// Loads and saves <see cref="AppSettings"/> as JSON to <c>appsettings.json</c>
/// located next to the application executable (AppContext.BaseDirectory).
/// </summary>
/// <remarks>
/// On Linux (system-wide install), consider redirecting to
/// <c>~/.config/EduTSAdmin/appsettings.json</c> for per-user storage.
/// </remarks>
public sealed class SettingsService : ISettingsService
{
    private static readonly string SettingsPath =
        Path.Combine(AppContext.BaseDirectory, "appsettings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // Allow C-style comments in JSON (as used in our appsettings.json template)
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <inheritdoc />
    public AppSettings Load()
    {
        if (!File.Exists(SettingsPath))
            return new AppSettings(); // Return hardcoded defaults if file is missing

        try
        {
            var json = File.ReadAllText(SettingsPath);
            return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions)
                   ?? new AppSettings();
        }
        catch (Exception ex)
        {
            // On a corrupted/invalid file: log the error and fall back to defaults.
            // This prevents the app from crashing on a bad configuration file.
            System.Diagnostics.Trace.TraceWarning(
                $"[SettingsService] Failed to load settings from '{SettingsPath}': {ex.Message}");
            return new AppSettings();
        }
    }

    /// <inheritdoc />
    public async Task SaveAsync(AppSettings settings, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        // Serialize with comments stripped (System.Text.Json cannot write comments)
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        await File.WriteAllTextAsync(SettingsPath, json, ct).ConfigureAwait(false);
    }

    public Task SaveAsync(AppSettings settings, CancellationToken? ct = null)
    {
        throw new NotImplementedException();
    }
}
