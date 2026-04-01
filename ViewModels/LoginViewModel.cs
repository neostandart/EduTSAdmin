using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Controls.ApplicationLifetimes;
using EduTSAdmin.Services;
using EduTSAdmin.Views;
using System;
using System.Threading.Tasks;

namespace EduTSAdmin.ViewModels;

/// <summary>
/// ViewModel for the login/authentication screen.
///
/// The View provides a PasswordBox whose value is passed to the ViewModel
/// at the moment the Login command executes (via <see cref="PasswordProvider"/>),
/// keeping the plaintext password out of the observable property graph.
/// </summary>
public sealed partial class LoginViewModel : ViewModelBase
{
    private readonly ISettingsService _settings;
    private readonly IDatabaseService _db;

    // ─── Bound properties ─────────────────────────────────────────────────────

    /// <summary>Connection string or server address entered by the user.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private string _connectionString = string.Empty;

    [ObservableProperty] private string  _statusMessage = string.Empty;
    [ObservableProperty] private bool    _isBusy;
    [ObservableProperty] private bool    _hasError;

    // ─── Password bridge ──────────────────────────────────────────────────────

    /// <summary>
    /// Set by the view's code-behind.
    /// Returns the current password from the PasswordBox without storing it
    /// in an observable property (which would expose it in logs/snapshots).
    /// </summary>
    public Func<string>? PasswordProvider { get; set; }

    // ─── Constructor ──────────────────────────────────────────────────────────

    public LoginViewModel(ISettingsService settings, IDatabaseService db)
    {
        _settings = settings;
        _db       = db;
        // Pre-fill with the stored connection string
        ConnectionString = settings.Load().ConnectionString;
    }

    // ─── Commands ─────────────────────────────────────────────────────────────

    [RelayCommand(CanExecute = nameof(CanLogin))]
    private async Task LoginAsync()
    {
        IsBusy        = true;
        HasError      = false;
        StatusMessage = string.Empty;

        try
        {
            var cs = BuildConnectionString();
            var ok = await _db.TestConnectionAsync(cs).ConfigureAwait(false);

            if (!ok)
            {
                HasError = true;
                StatusMessage = "Connection failed. Check the connection string and server availability.";
                return;
            }

            // Persist the verified connection string
            var s = _settings.Load();
            s.ConnectionString = cs;
            await _settings.SaveAsync(s).ConfigureAwait(false);

            // Switch to the main window (must run on the UI thread)
            Avalonia.Threading.Dispatcher.UIThread.Post(OpenMainWindow);
        }
        catch (Exception ex)
        {
            HasError      = true;
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanLogin() => !string.IsNullOrWhiteSpace(ConnectionString);

    // ─── Helpers ─────────────────────────────────────────────────────────────

    private string BuildConnectionString()
    {
        // If the user typed a full ADO.NET connection string, use it as-is.
        // Otherwise treat the field as a server address and build a string.
        /* Grigory. Этот код сгенерил Claude Opus, и мне он кажется подозрительным. Особенно проверка на ";".
        if (ConnectionString.Contains(';'))
            return ConnectionString;

        var password = PasswordProvider?.Invoke() ?? string.Empty;
        return $"Server={ConnectionString};Trusted_Connection=True;TrustServerCertificate=True;";
        */

        // мой вариант
        var result = ConnectionString;
        var password = PasswordProvider?.Invoke() ?? string.Empty;

        if (!String.IsNullOrEmpty(password))
        {
            if (!result.EndsWith(";")) result += ";";
            result += $"Password={password}";
        }

        return result;
    }

    private static void OpenMainWindow()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime
            is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainVm = App.Services.GetRequiredService<MainWindowViewModel>();

            var mainWindow = new MainWindow { DataContext = mainVm };
            mainWindow.Show();
            desktop.MainWindow?.Close();
            desktop.MainWindow = mainWindow;
        }
    }
}

// Extension helper (avoids referencing Microsoft.Extensions.DI namespace everywhere)
file static class ServiceProviderExtensions
{
    public static T GetRequiredService<T>(this IServiceProvider sp) where T : notnull
        => (T)sp.GetService(typeof(T))!;
}
