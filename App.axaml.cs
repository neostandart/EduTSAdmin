using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using Microsoft.Extensions.DependencyInjection;
using EduTSAdmin.Services;
using EduTSAdmin.ViewModels;
using EduTSAdmin.Views;
using System;
using System.Linq;

namespace EduTSAdmin;

/// <summary>
/// Root Avalonia application class.
/// Bootstraps the DI container, applies the saved theme and language,
/// and launches the login window as the initial UI entry point.
/// </summary>
public partial class App : Application
{
    // ─── Application-wide service provider ───────────────────────────────────

    /// <summary>
    /// DI service provider initialized during framework startup.
    /// Accessible throughout the application via App.Services.GetRequiredService&lt;T&gt;().
    /// </summary>
    public static IServiceProvider Services { get; private set; } = null!;

    // ─── Avalonia lifecycle ───────────────────────────────────────────────────

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        // ── 1. Build and register services ──────────────────────────────────
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);
        Services = serviceCollection.BuildServiceProvider();

        // ── 2. Load persisted settings and apply UI preferences ─────────────
        var settings = Services.GetRequiredService<ISettingsService>().Load();
        ApplyTheme(settings.Theme);
        ApplyLanguage(settings.Language);

        // ── 3. Show the login window ─────────────────────────────────────────
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new LoginView
            {
                DataContext = Services.GetRequiredService<LoginViewModel>()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    // ─── DI registration ──────────────────────────────────────────────────────

    private static void ConfigureServices(IServiceCollection services)
    {
        // Settings (singleton: one shared instance for the app lifetime)
        services.AddSingleton<ISettingsService, SettingsService>();

        // Database services (transient: each consumer gets its own instance)
        services.AddTransient<IDatabaseService, DatabaseService>();
        services.AddTransient<IBackupService,   BackupService>();

        // ViewModels (transient: fresh instances for each resolve)
        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<BackupViewModel>();
        services.AddTransient<SqlQueryViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<DemoViewModel>();
    }

    // ─── Theme management ────────────────────────────────────────────────────

    /// <summary>
    /// Switches between Fluent Light and Fluent Dark themes at runtime.
    /// All ThemeVariant-aware resources update automatically via data binding.
    /// </summary>
    /// <param name="themeName">"Light" or "Dark" (case-insensitive).</param>
    public static void ApplyTheme(string themeName)
    {
        // ThemeVariant.Dark / ThemeVariant.Light are static singletons in Avalonia 11.
        Current!.RequestedThemeVariant = themeName.Equals("Light", StringComparison.OrdinalIgnoreCase)
            ? ThemeVariant.Light
            : ThemeVariant.Dark;
    }

    // ─── Localization ────────────────────────────────────────────────────────

    /// <summary>
    /// Swaps the active localization ResourceDictionary at runtime.
    /// All strings bound via {DynamicResource} in AXAML update automatically.
    /// </summary>
    /// <param name="language">"ru" for Russian, "en" for English.</param>
    public static void ApplyLanguage(string language)
    {
        var langCode = language.ToLowerInvariant() == "ru" ? "ru" : "en";

        var uri = new Uri($"avares://EduTSAdmin/Assets/Localization/{langCode}.axaml");

        var merged = Current!.Resources.MergedDictionaries;

        // Remove the previously loaded localization dictionary (if any)
        var existing = merged
            .OfType<ResourceInclude>()
            .FirstOrDefault(d => d.Source?.AbsolutePath.Contains("/Localization/") == true);

        if (existing is not null)
            merged.Remove(existing);

        // Add the new language dictionary; DynamicResource bindings pick it up instantly
        merged.Add(new ResourceInclude(uri) { Source = uri });
    }
}
