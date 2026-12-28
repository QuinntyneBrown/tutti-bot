using System.Text.Json;

namespace TuttiBot.Host;

/// <summary>
/// What the installer wrote beside the host. A LaunchAgent and a scheduled task do not see the shell's PATH, so it
/// holds the full path of the Node.js that the installer checked.
/// </summary>
public static class InstallFile
{
    public const string Name = "install.json";

    private const string InPath = "node";

    public static string NodePath(string programFolder)
    {
        try
        {
            using var file = JsonDocument.Parse(File.ReadAllText(Path.Combine(programFolder, Name)));
            return file.RootElement.GetProperty("node").GetString() ?? InPath;
        }
        catch (Exception unreadable) when (unreadable is IOException or UnauthorizedAccessException or JsonException
            or KeyNotFoundException or InvalidOperationException)
        {
            return InPath; // Not installed, as in development.
        }
    }
}
