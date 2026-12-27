using System.Diagnostics;

namespace TuttiBot.Testing;

/// <summary>A keychain file of a test's own, never the login keychain.</summary>
public sealed class TemporaryKeychain : IDisposable
{
    private const string Password = "synthetic";
    private readonly TempFolder folder = new();

    public TemporaryKeychain() => Run("create-keychain", "-p", Password, Path);

    public string Folder => folder.Path;

    public string Path => System.IO.Path.Combine(Folder, "test.keychain");

    public void Lock() => Run("lock-keychain", Path);

    public void Unlock() => Run("unlock-keychain", "-p", Password, Path);

    public void Dispose()
    {
        Run("delete-keychain", Path);
        folder.Dispose();
    }

    private static void Run(params string[] arguments)
    {
        using var process = Process.Start(new ProcessStartInfo("/usr/bin/security", arguments))!;
        process.WaitForExit();
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"security {arguments[0]} failed.");
        }
    }
}
