namespace TuttiBot.Architecture.Tests;

/// <summary>The C# files of the checkout, without build outputs.</summary>
internal static class SourceFiles
{
    public static IEnumerable<string> All(params string[] folders)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "TuttiBot.slnx")))
        {
            root = root.Parent;
        }

        var separator = Path.DirectorySeparatorChar;
        return folders
            .SelectMany(folder => Directory.EnumerateFiles(Path.Combine(root!.FullName, folder), "*.cs", SearchOption.AllDirectories))
            .Where(file => !file.Contains($"{separator}bin{separator}") && !file.Contains($"{separator}obj{separator}"));
    }
}
