namespace TuttiBot.Host.Security;

/// <summary>One pipe for each data folder, so that two hosts on one computer do not share it.</summary>
public static class PipeName
{
    public static string For(string dataFolder) => "tuttibot-" + Hashes.Of(Path.GetFullPath(dataFolder))[..16];
}
