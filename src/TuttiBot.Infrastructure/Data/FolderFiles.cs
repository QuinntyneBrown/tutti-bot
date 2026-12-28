using System.IO.Enumeration;
using TuttiBot.Application.Changes;

namespace TuttiBot.Infrastructure.Data;

/// <summary>Lists the files in a folder and the folders in it. A link to a folder is listed and never entered.</summary>
internal static class FolderFiles
{
    /// <summary>What browsers and office programs write beside or before the file itself.</summary>
    private static readonly string[] Unfinished = [".tmp", ".part", ".crdownload", ".download"];

    private static readonly EnumerationOptions Everything =
        new() { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.System };

    /// <summary>Empty when the folder is missing.</summary>
    public static IEnumerable<FoundFile> In(string folder) => RealPath.Of(folder) is not { } root || !Directory.Exists(root)
        ? []
        : new FileSystemEnumerable<FileSystemInfo>(root, (ref FileSystemEntry entry) => entry.ToFileSystemInfo(), Everything)
        {
            ShouldIncludePredicate = (ref FileSystemEntry entry) => (!entry.IsDirectory || IsLink(ref entry)) && !IsSkipped(entry.FileName),
            ShouldRecursePredicate = (ref FileSystemEntry entry) => !IsLink(ref entry) && !IsSkipped(entry.FileName),
        }.Select(entry => Look(root, entry)).OfType<FoundFile>();

    private static bool IsLink(ref FileSystemEntry entry) => (entry.Attributes & FileAttributes.ReparsePoint) != 0;

    private static bool IsSkipped(ReadOnlySpan<char> name)
    {
        foreach (var ending in Unfinished)
        {
            if (name.EndsWith(ending, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return name.StartsWith(".") || name.StartsWith("~$");
    }

    // Null for what went meanwhile, a broken link, and a link to something in the folder, which is listed itself.
    private static FoundFile? Look(string root, FileSystemInfo entry)
    {
        if (entry.LinkTarget is not null)
        {
            return RealPath.Of(entry.FullName) is { } real && !RealPath.IsInside(root, real)
                ? new(entry.FullName, 0, DateTimeOffset.UnixEpoch, LeadsOutside: true)
                : null;
        }

        try
        {
            var file = new FileInfo(entry.FullName);
            return new(file.FullName, file.Length, file.LastWriteTimeUtc);
        }
        catch (IOException)
        {
            return null;
        }
    }
}
