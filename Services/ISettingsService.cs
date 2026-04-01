using EduTSAdmin.Models;
using System.Threading;
using System.Threading.Tasks;

namespace EduTSAdmin.Services;

/// <summary>
/// Contract for loading and persisting <see cref="AppSettings"/>.
/// </summary>
public interface ISettingsService
{
    /// <summary>Loads settings from persistent storage (appsettings.json).</summary>
    AppSettings Load();

    /// <summary>Persists the given settings to storage asynchronously.</summary>
    Task SaveAsync(AppSettings settings, CancellationToken ct = default);
}
