using System.Diagnostics;

namespace TuttiBot.Testing;

/// <summary>Creates filesystem links in tests, falling back to NTFS junctions on Windows without symlink privilege.</summary>
public static class TestLinks
{
    private const int ErrorPrivilegeNotHeld = unchecked((int)0x80070522);
    private static readonly Lazy<bool> FileSymlinks = new(ProbeFileSymlinks);

    public static bool SupportsFileSymlinks() => FileSymlinks.Value;

    public static string DirectoryLink(string linkPath, string targetPath)
    {
        try
        {
            return Directory.CreateSymbolicLink(linkPath, targetPath).FullName;
        }
        catch (IOException ex) when (OperatingSystem.IsWindows() && ex.HResult == ErrorPrivilegeNotHeld)
        {
            CreateJunction(linkPath, targetPath);
            return linkPath;
        }
    }

    public static string FileLink(string linkPath, string targetPath)
    {
        try
        {
            return File.CreateSymbolicLink(linkPath, targetPath).FullName;
        }
        catch (IOException ex) when (OperatingSystem.IsWindows() && ex.HResult == ErrorPrivilegeNotHeld)
        {
            var junction = Path.Combine(
                Path.GetDirectoryName(linkPath)!,
                Path.GetFileNameWithoutExtension(linkPath) + "-dir");
            CreateJunction(junction, Path.GetDirectoryName(targetPath)!);
            return Path.Combine(junction, Path.GetFileName(targetPath)!);
        }
    }

    private static void CreateJunction(string linkPath, string targetPath)
    {
        using var process = Process.Start(new ProcessStartInfo("cmd.exe", ["/c", "mklink", "/J", linkPath, targetPath])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        }) ?? throw new InvalidOperationException("Could not start cmd.exe to create NTFS junction.");
        process.WaitForExit();
        if (process.ExitCode != 0)
        {
            throw new IOException($"mklink /J failed ({process.ExitCode}): {process.StandardError.ReadToEnd()}");
        }
    }

    private static bool ProbeFileSymlinks()
    {
        using var temp = new TempFolder();
        var target = Path.Combine(temp.Path, "target.txt");
        var link = Path.Combine(temp.Path, "link.txt");
        File.WriteAllText(target, "probe");
        try
        {
            File.CreateSymbolicLink(link, target);
            return true;
        }
        catch (IOException ex) when (OperatingSystem.IsWindows() && ex.HResult == ErrorPrivilegeNotHeld)
        {
            return false;
        }
    }
}
