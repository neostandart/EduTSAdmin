using CommunityToolkit.Mvvm.ComponentModel;

namespace EduTSAdmin.ViewModels;

/// <summary>
/// Placeholder ViewModel for the "Demo / Future Features" page.
///
/// This page is intentionally minimal — it demonstrates the pattern
/// for adding new functional pages to the application.
///
/// To add a real page:
///   1. Replace this ViewModel's body with the appropriate state and commands.
///   2. Replace DemoPage.axaml with the corresponding UI.
///   3. Register the ViewModel in App.axaml.cs ConfigureServices().
///   4. Add a DataTemplate in App.axaml mapping this ViewModel to its View.
/// </summary>
public sealed partial class DemoViewModel : ViewModelBase
{
    public override string TitleKey => "Nav_Demo";

    [ObservableProperty]
    private string _placeholderText = "This page is reserved for future functionality.";
}
