using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EduTSAdmin.Models;
using EduTSAdmin.Services;

namespace EduTSAdmin.ViewModels;

/// <summary>
/// ViewModel for the "Backup Management" page.
///
/// Exposes commands to create, delete, and restore database backups,
/// and maintains an ObservableCollection of discovered backup files.
/// </summary>
public sealed partial class BackupViewModel : ViewModelBase
{
    private readonly IBackupService   _backup;
    private readonly ISettingsService _settings;

    // ─── Navigation metadata ──────────────────────────────────────────────────
    public override string TitleKey  => "Nav_Backup";
    public override string IconData  =>
        "M12,3C7.58,3 4,4.79 4,7C4,9.21 7.58,11 12,11C16.42,11 20,9.21 20,7C20,4.79 16.42,3 12,3M4,9V12C4,14.21 7.58,16 12,16C16.42,16 20,14.21 20,12V9C20,11.21 16.42,13 12,13C7.58,13 4,11.21 4,9M4,14V17C4,19.21 7.58,21 12,21C16.42,21 20,19.21 20,17V14C20,16.21 16.42,18 12,18C7.58,18 4,16.21 4,14Z";

    // ─── Observable state ─────────────────────────────────────────────────────

    /// <summary>The list of backup files discovered in the backup directory.</summary>
    public ObservableCollection<BackupItem> Backups { get; } = [];

    [ObservableProperty] private BackupItem? _selectedBackup;
    [ObservableProperty] private bool        _isBusy;
    [ObservableProperty] private string      _statusMessage = string.Empty;
    [ObservableProperty] private bool        _hasError;

    /// <summary>
    /// Name of the database to back up or restore INTO.
    /// Read from the connection string by default; can be overridden by the user.
    /// </summary>
    [ObservableProperty] private string _databaseName = "";

    // ─── Constructor ──────────────────────────────────────────────────────────

    public BackupViewModel(IBackupService backup, ISettingsService settings)
    {
        _backup   = backup;
        _settings = settings;

        // Extract database name from the stored connection string (best-effort)
        TryParseDatabaseName(settings.Load().ConnectionString);
    }

    // ─── Commands ─────────────────────────────────────────────────────────────

    /// <summary>Refreshes the backup list from the configured backup directory.</summary>
    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsBusy = true;
        try
        {
            var items = await _backup.GetBackupsAsync().ConfigureAwait(false);
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                Backups.Clear();
                foreach (var item in items) Backups.Add(item);
                StatusMessage = $"Found {items.Count} backup(s).";
            });
        }
        catch (Exception ex) { SetError(ex.Message); }
        finally { IsBusy = false; }
    }

    /// <summary>Creates a new timestamped compressed backup.</summary>
    [RelayCommand]
    private async Task CreateBackupAsync()
    {
        IsBusy = true; HasError = false;
        StatusMessage = "Creating backup…";
        try
        {
            var item = await _backup.CreateBackupAsync(DatabaseName).ConfigureAwait(false);
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                Backups.Insert(0, item);
                StatusMessage = $"Backup created: {item.Name}";
            });
        }
        catch (Exception ex) { SetError(ex.Message); }
        finally { IsBusy = false; }
    }

    /// <summary>Deletes the selected backup file from disk.</summary>
    [RelayCommand(CanExecute = nameof(HasSelectedBackup))]
    private async Task DeleteBackupAsync()
    {
        if (SelectedBackup is null) return;
        IsBusy = true;
        try
        {
            var item = SelectedBackup;
            await _backup.DeleteBackupAsync(item).ConfigureAwait(false);
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                Backups.Remove(item);
                StatusMessage = $"Deleted: {item.Name}";
            });
        }
        catch (Exception ex) { SetError(ex.Message); }
        finally { IsBusy = false; }
    }

    /// <summary>Restores the database from the selected backup.</summary>
    [RelayCommand(CanExecute = nameof(HasSelectedBackup))]
    private async Task RestoreBackupAsync()
    {
        if (SelectedBackup is null) return;
        IsBusy = true;
        StatusMessage = "Restoring… This may take several minutes.";
        try
        {
            await _backup.RestoreBackupAsync(SelectedBackup, DatabaseName)
                         .ConfigureAwait(false);
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                StatusMessage = "Restore completed successfully.");
        }
        catch (Exception ex) { SetError(ex.Message); }
        finally { IsBusy = false; }
    }

    // ─── CanExecute guards ────────────────────────────────────────────────────

    private bool HasSelectedBackup() => SelectedBackup is not null;

    partial void OnSelectedBackupChanged(BackupItem? value)
    {
        DeleteBackupCommand.NotifyCanExecuteChanged();
        RestoreBackupCommand.NotifyCanExecuteChanged();
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────

    private void SetError(string msg)
    {
        HasError      = true;
        StatusMessage = msg;
    }

    private void TryParseDatabaseName(string connectionString)
    {
        // Best-effort extraction of "Database=XYZ" or "Initial Catalog=XYZ"
        foreach (var part in connectionString.Split(';'))
        {
            var kv = part.Split('=', 2);
            if (kv.Length == 2 &&
                (kv[0].Trim().Equals("Database", StringComparison.OrdinalIgnoreCase) ||
                 kv[0].Trim().Equals("Initial Catalog", StringComparison.OrdinalIgnoreCase)))
            {
                DatabaseName = kv[1].Trim();
                break;
            }
        }
    }
}
