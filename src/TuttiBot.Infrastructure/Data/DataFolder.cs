using System.Runtime.Versioning;
using System.Security.AccessControl;
using System.Security.Principal;

namespace TuttiBot.Infrastructure.Data;

/// <summary>The folder that holds the database, the lock and the logs, readable by the owner only.</summary>
public sealed record DataFolder(string Path)
{
    public static string Default => System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify),
        "TuttiBot");

    public void Create()
    {
        Directory.CreateDirectory(Path);
        if (OperatingSystem.IsWindows())
        {
            Protect(new DirectoryInfo(Path));
        }
        else
        {
            File.SetUnixFileMode(Path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }
    }

    /// <summary>Gives the folder and all in it to the current user alone and takes nothing over from the folder above.</summary>
    [SupportedOSPlatform("windows")]
    private static void Protect(DirectoryInfo folder)
    {
        using var identity = WindowsIdentity.GetCurrent();
        var access = new DirectorySecurity();
        access.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
        access.AddAccessRule(new FileSystemAccessRule(
            identity.User!, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
            PropagationFlags.None, AccessControlType.Allow));
        folder.SetAccessControl(access);
    }
}
