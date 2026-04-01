using Avalonia.Controls;
using EduTSAdmin.ViewModels;

namespace EduTSAdmin.Views;

/// <summary>
/// Code-behind for <see cref="LoginView"/>.
///
/// Key responsibility: bridge the PasswordBox value to the ViewModel without
/// exposing the password as an observable property (which could leak into
/// logs, memory dumps, or data-binding diagnostics).
/// </summary>
public partial class LoginView : Window
{
    public LoginView()
    {
        InitializeComponent();

        // Wire up the password provider after the XAML tree is ready
        this.Loaded += (_, _) =>
        {
            if (DataContext is LoginViewModel vm)
            {
                var passwordBox = this.FindControl<TextBox>("PasswordBox");
                // Provide a delegate that reads the password on demand (at login time only)
                vm.PasswordProvider = () => passwordBox?.Text ?? string.Empty;
            }
        };
    }
}
