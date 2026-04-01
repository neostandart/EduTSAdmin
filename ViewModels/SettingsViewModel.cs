using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EduTSAdmin.Models;
using EduTSAdmin.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduTSAdmin.ViewModels;

/// <summary>
/// ViewModel for the "Settings" page.
///
/// Allows users to edit the database connection string, select the UI language,
/// and switch the UI theme — all without restarting the application.
/// </summary>
public sealed partial class SettingsViewModel : ViewModelBase
{
    private readonly ISettingsService  _settings;
    private readonly IDatabaseService  _db;

    // ─── Navigation metadata ──────────────────────────────────────────────────
    public override string TitleKey => "Nav_Settings";

    // ─── Available options ────────────────────────────────────────────────────

    public IReadOnlyList<string> AvailableLanguages { get; } = ["ru", "en"];
    public IReadOnlyList<string> AvailableThemes    { get; } = ["Dark", "Light"];

    // ─── Observable state ─────────────────────────────────────────────────────

    [ObservableProperty] private string _connectionString = string.Empty;
    [ObservableProperty] private string _backupDirectory  = string.Empty;
    [ObservableProperty] private string _selectedLanguage = "ru";
    [ObservableProperty] private string _selectedTheme    = "Dark";
    [ObservableProperty] private string _statusMessage    = string.Empty;
    [ObservableProperty] private bool   _hasError;
    [ObservableProperty] private bool   _isBusy;

    // ─── Constructor ──────────────────────────────────────────────────────────

    public SettingsViewModel(ISettingsService settings, IDatabaseService db)
    {
        _settings = settings;
        _db       = db;
        LoadFromSettings();
    }

    // ─── Commands ─────────────────────────────────────────────────────────────

    /// <summary>Tests the current connection string without saving.</summary>
    [RelayCommand]
    private async Task TestConnectionAsync()
    {
        IsBusy        = true;
        HasError      = false;
        StatusMessage = "Testing connection…";
        try
        {
            var ok = await _db.TestConnectionAsync(ConnectionString).ConfigureAwait(false);
            StatusMessage = ok
                ? "Connection successful!"
                : "Connection failed. Check the server address and credentials.";
            HasError = !ok;
        }
        catch (Exception ex) { HasError = true; StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    /// <summary>Persists current settings and applies theme + language changes immediately.</summary>
    [RelayCommand]
    private async Task SaveAsync()
    {
        IsBusy = true;
        try
        {
            var settings = new AppSettings
            {
                ConnectionString = ConnectionString,
                BackupDirectory  = BackupDirectory,
                Language         = SelectedLanguage,
                Theme            = SelectedTheme
            };
            await _settings.SaveAsync(settings).ConfigureAwait(false);

            // Apply visual changes on the UI thread without restarting the application
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                App.ApplyTheme(SelectedTheme);
                App.ApplyLanguage(SelectedLanguage);
                StatusMessage = "Settings saved successfully.";
            });
        }
        catch (Exception ex) { HasError = true; StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    /// <summary>Discards unsaved changes and reloads from file.</summary>
    [RelayCommand]
    private void Reset() => LoadFromSettings();

    // ─── Helpers ─────────────────────────────────────────────────────────────

    private void LoadFromSettings()
    {
        var s = _settings.Load();
        ConnectionString = s.ConnectionString;
        BackupDirectory  = s.BackupDirectory;
        SelectedLanguage = s.Language;
        SelectedTheme    = s.Theme;
        StatusMessage    = string.Empty;
        HasError         = false;
    }
}
