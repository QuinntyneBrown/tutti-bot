using System.Diagnostics;

namespace TuttiBot.Infrastructure.Processes;

/// <summary>The only place that starts a process. Each argument reaches it as it is, since no shell reads it (L2-054).</summary>
public static class ProcessRunner
{
    /// <summary>Starts a child that is spoken to over its standard input and output.</summary>
    public static Process StartChild(string program, params string[] arguments) => Start(new ProcessStartInfo(program, arguments)
    {
        RedirectStandardInput = true,
        RedirectStandardOutput = true,
        UseShellExecute = false,
        CreateNoWindow = true,
    });

    /// <summary>Opens a web address in the owner's browser.</summary>
    public static void OpenInBrowser(Uri address)
    {
        if (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps)
        {
            throw new ArgumentException("Only a web address can be opened.", nameof(address));
        }

        var (program, arguments) = Browser(address.AbsoluteUri);
        Start(new ProcessStartInfo(program, arguments) { UseShellExecute = false }).Dispose();
    }

    internal static (string Program, string[] Arguments) Browser(string address) =>
        OperatingSystem.IsWindows() ? (Path.Combine(Environment.SystemDirectory, "rundll32.exe"), ["url.dll,FileProtocolHandler", address])
        : OperatingSystem.IsMacOS() ? ("/usr/bin/open", [address])
        : ("xdg-open", [address]);

    private static Process Start(ProcessStartInfo start) =>
        Process.Start(start) ?? throw new InvalidOperationException($"{Path.GetFileName(start.FileName)} did not start.");
}
