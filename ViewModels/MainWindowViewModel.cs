using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace EduTSAdmin.ViewModels;

/// <summary>
/// ViewModel for the main application shell (MainWindow).
///
/// Responsibilities:
///   • Owns the collection of available navigation pages.
///   • Tracks the currently selected page (CurrentPage).
///   • Exposes the Navigate command used by the sidebar ListBox.
/// </summary>
public sealed partial class MainWindowViewModel : ViewModelBase
{
    // ─── Navigation state ─────────────────────────────────────────────────────

    /// <summary>All available sidebar navigation entries (populated in constructor).</summary>
    public ObservableCollection<NavigationEntry> NavigationItems { get; } = [];

    /// <summary>The currently displayed page ViewModel.</summary>
    [ObservableProperty]
    private ViewModelBase? _currentPage;

    /// <summary>The currently selected sidebar entry (two-way bound to the ListBox).</summary>
    [ObservableProperty]
    private NavigationEntry? _selectedItem;

    // ─── Constructor ──────────────────────────────────────────────────────────

    public MainWindowViewModel(
        BackupViewModel backupVm,
        SqlQueryViewModel sqlVm,
        SettingsViewModel settingsVm,
        DemoViewModel demoVm)
    {
        // Register all pages. TitleKey maps to a string in the active
        // ResourceDictionary (ru.axaml / en.axaml) for localized labels.
        NavigationItems.Add(new NavigationEntry("Nav_Backup",
            // Database/cylinder icon (Material Design)
            "M12,3C7.58,3 4,4.79 4,7C4,9.21 7.58,11 12,11C16.42,11 20,9.21 20,7C20,4.79 16.42,3 12,3M4,9V12C4,14.21 7.58,16 12,16C16.42,16 20,14.21 20,12V9C20,11.21 16.42,13 12,13C7.58,13 4,11.21 4,9M4,14V17C4,19.21 7.58,21 12,21C16.42,21 20,19.21 20,17V14C20,16.21 16.42,18 12,18C7.58,18 4,16.21 4,14Z",
            backupVm));

        NavigationItems.Add(new NavigationEntry("Nav_SqlQuery",
            // Terminal/console icon
            "M20,19V7H4V19H20M20,3A2,2 0 0,1 22,5V19A2,2 0 0,1 20,21H4A2,2 0 0,1 2,19V5C2,3.89 2.9,3 4,3H20M13,17V15H18V17H13M9.58,13L8.17,11.58L10.75,9L8.17,6.41L9.58,5L13.58,9L9.58,13Z",
            sqlVm));

        NavigationItems.Add(new NavigationEntry("Nav_Settings",
            // Gear/settings icon
            "M12,15.5A3.5,3.5 0 0,1 8.5,12A3.5,3.5 0 0,1 12,8.5A3.5,3.5 0 0,1 15.5,12A3.5,3.5 0 0,1 12,15.5M19.43,12.97C19.47,12.65 19.5,12.33 19.5,12C19.5,11.67 19.47,11.34 19.43,11L21.54,9.37C21.73,9.22 21.78,8.95 21.66,8.73L19.66,5.27C19.54,5.05 19.27,4.96 19.05,5.05L16.56,6.05C16.04,5.66 15.5,5.32 14.87,5.07L14.5,2.42C14.46,2.18 14.25,2 14,2H10C9.75,2 9.54,2.18 9.5,2.42L9.13,5.07C8.5,5.32 7.96,5.66 7.44,6.05L4.95,5.05C4.73,4.96 4.46,5.05 4.34,5.27L2.34,8.73C2.21,8.95 2.27,9.22 2.46,9.37L4.57,11C4.53,11.34 4.5,11.67 4.5,12C4.5,12.33 4.53,12.65 4.57,12.97L2.46,14.63C2.27,14.78 2.21,15.05 2.34,15.27L4.34,18.73C4.46,18.95 4.73,19.03 4.95,18.95L7.44,17.94C7.96,18.34 8.5,18.68 9.13,18.93L9.5,21.58C9.54,21.82 9.75,22 10,22H14C14.25,22 14.46,21.82 14.5,21.58L14.87,18.93C15.5,18.67 16.04,18.34 16.56,17.94L19.05,18.95C19.27,19.03 19.54,18.95 19.66,18.73L21.66,15.27C21.78,15.05 21.73,14.78 21.54,14.63L19.43,12.97Z",
            settingsVm));

        NavigationItems.Add(new NavigationEntry("Nav_Demo",
            // Extensions/puzzle icon
            "M20.5,11H19V7C19,5.89 18.1,5 17,5H13V3.5A2.5,2.5 0 0,0 10.5,1A2.5,2.5 0 0,0 8,3.5V5H4A2,2 0 0,0 2,7V10.8H3.5C5,10.8 6.2,12 6.2,13.5C6.2,15 5,16.2 3.5,16.2H2V20A2,2 0 0,0 4,22H7.8V20.5C7.8,19 9,17.8 10.5,17.8C12,17.8 13.2,19 13.2,20.5V22H17A2,2 0 0,0 19,20V16H20.5A2.5,2.5 0 0,0 23,13.5A2.5,2.5 0 0,0 20.5,11Z",
            demoVm));

        // Activate the first page on startup
        SelectedItem = NavigationItems[0];
        CurrentPage  = SelectedItem.ViewModel;
    }

    // ─── Commands ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Navigates to the page associated with the given <see cref="NavigationEntry"/>.
    /// Bound to the sidebar ListBox's SelectionChanged.
    /// </summary>
    [RelayCommand]
    private void Navigate(NavigationEntry? entry)
    {
        if (entry is not null)
            CurrentPage = entry.ViewModel;
    }

    // Sync CurrentPage whenever SelectedItem changes
    partial void OnSelectedItemChanged(NavigationEntry? value)
    {
        if (value is not null)
            CurrentPage = value.ViewModel;
    }
}

// ─── Supporting type ──────────────────────────────────────────────────────────

/// <summary>
/// Describes a single sidebar navigation entry.
/// </summary>
/// <param name="TitleKey">ResourceDictionary key for the localized label.</param>
/// <param name="IconData">SVG path data for the sidebar icon.</param>
/// <param name="ViewModel">The page ViewModel activated when selected.</param>
public sealed record NavigationEntry(
    string TitleKey,
    string IconData,
    ViewModelBase ViewModel);
