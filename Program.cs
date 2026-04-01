using Avalonia;
using System;

namespace EduTSAdmin;

/// <summary>
/// Application entry point.
/// Avalonia requires a separate, static entry point (distinct from the App class)
/// to enable the XAML designer and native embedding scenarios.
/// </summary>
internal sealed class Program
{
    // STAThread is required on Windows for COM interop:
    // clipboard access, native file/folder dialogs, shell integration, etc.
    // On Linux this attribute is silently ignored.
    [STAThread]
    public static int Main(string[] args)
        => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    /// <summary>
    /// Configures and returns the Avalonia application builder.
    /// This method is also invoked by the Avalonia XAML previewer — keep it
    /// free of side-effects that require a running database connection.
    /// </summary>
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
               // Automatically selects the correct native platform backend:
               // Win32 on Windows, X11 or Wayland on Linux.
               .UsePlatformDetect()
               // Embeds the Inter variable font for consistent rendering on all OSes.
               .WithInterFont()
               // Routes Avalonia diagnostic messages to .NET's System.Diagnostics.Trace.
               .LogToTrace();
}
