namespace TuttiBot.Infrastructure.Data;

/// <summary>Where a path really leads, with the links in every part of it followed.</summary>
public static class RealPath
{
    private const int MostLinks = 40;

    private static StringComparison Compared =>
        OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

    /// <summary>Null when the path is not a full one, does not exist or its links run in a circle.</summary>
    public static string? Of(string path)
    {
        if (!Path.IsPathFullyQualified(path) || path.Contains('\0'))
        {
            return null;
        }

        try
        {
            return Follow(Path.TrimEndingDirectorySeparator(Path.GetFullPath(path)), 0);
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
    }

    /// <summary>Is <paramref name="real"/> inside <paramref name="folder"/>? Both are real paths.</summary>
    public static bool IsInside(string folder, string real) => real.StartsWith(Path.TrimEndingDirectorySeparator(folder) + Path.DirectorySeparatorChar, Compared);

    public static bool IsOther(string path, string other) => !path.Equals(other, Compared);

    private static string? Follow(string path, int links)
    {
        if (Path.GetDirectoryName(path) is not { } above)
        {
            return path; // The root.
        }

        if (links > MostLinks || Follow(above, links) is not { } parent)
        {
            return null;
        }

        var own = Path.Combine(parent, Path.GetFileName(path));
        FileSystemInfo entry = Directory.Exists(own) ? new DirectoryInfo(own) : new FileInfo(own);
        if (entry.LinkTarget is { } target)
        {
            return Follow(Path.TrimEndingDirectorySeparator(Path.GetFullPath(target, parent)), links + 1);
        }

        return entry.Exists ? own : null;
    }
}
