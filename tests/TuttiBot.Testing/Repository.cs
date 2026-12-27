namespace TuttiBot.Testing;

public static class Repository
{
    /// <summary>The checkout the tests were built from: the folder that holds TuttiBot.slnx.</summary>
    public static string Root { get; } = Find();

    private static string Find()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "TuttiBot.slnx")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? throw new InvalidOperationException("TuttiBot.slnx was not found above the tests.");
    }
}
