namespace TuttiBot.Testing;

/// <summary>A folder of one test's own, deleted afterwards.</summary>
public sealed class TempFolder : IDisposable
{
    public string Path { get; } = Directory.CreateTempSubdirectory("tutti-bot-test-").FullName;

    public void Dispose()
    {
        try
        {
            RemoveJunctions(Path);
            Directory.Delete(Path, recursive: true);
        }
        catch (IOException)
        {
            // A process that is still closing may hold a file; the operating system clears temporary folders.
        }
    }

    private static void RemoveJunctions(string folder)
    {
        if (!Directory.Exists(folder))
        {
            return;
        }

        foreach (var child in Directory.EnumerateDirectories(folder))
        {
            var info = new DirectoryInfo(child);
            if ((info.Attributes & FileAttributes.ReparsePoint) != 0)
            {
                Directory.Delete(child, recursive: false);
            }
            else
            {
                RemoveJunctions(child);
            }
        }
    }
}
