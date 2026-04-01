using Avalonia.Controls;

namespace EduTSAdmin.Views;

/// <summary>
/// Code-behind for the main application shell window.
/// Business logic lives entirely in <see cref="ViewModels.MainWindowViewModel"/>;
/// this file remains minimal by design (MVVM separation of concerns).
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();
}
