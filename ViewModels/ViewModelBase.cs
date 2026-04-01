using CommunityToolkit.Mvvm.ComponentModel;

namespace EduTSAdmin.ViewModels;

/// <summary>
/// Base class for all ViewModels in EduTSAdmin.
///
/// Inherits <see cref="ObservableObject"/> from CommunityToolkit.Mvvm, which provides:
///   • A source-generated, allocation-efficient INotifyPropertyChanged implementation.
///   • SetProperty() helpers for field-backed and computed properties.
///   • OnPropertyChanged / OnPropertyChanging callback hooks.
///
/// Each derived class MUST be marked <c>partial</c> to allow the source
/// generators to emit backing code for [ObservableProperty] and [RelayCommand].
/// </summary>
public abstract partial class ViewModelBase : ObservableObject
{
    /// <summary>
    /// ResourceDictionary key used to look up the localized page title.
    /// Override in each page ViewModel to return the correct key.
    /// </summary>
    public virtual string TitleKey => GetType().Name.Replace("ViewModel", string.Empty);

    /// <summary>
    /// Material Design SVG path data for the navigation sidebar icon.
    /// Override in each page ViewModel with an appropriate icon path.
    /// </summary>
    public virtual string IconData =>
        "M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2Z";
}
