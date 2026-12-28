using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace TuttiBot.Host;

/// <summary>Hides the window that Windows opens for a console program that a scheduled task starts.</summary>
public static class ConsoleWindow
{
    private const int Hidden = 0;

    [SupportedOSPlatform("windows")]
    public static void Hide()
    {
        if (GetConsoleWindow() is var window && window != 0)
        {
            ShowWindow(window, Hidden);
        }
    }

    [DllImport("kernel32.dll")]
    private static extern nint GetConsoleWindow();

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ShowWindow(nint window, int command);
}
