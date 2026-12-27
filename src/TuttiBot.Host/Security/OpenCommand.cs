using System.Diagnostics;
using System.IO.Pipes;

namespace TuttiBot.Host.Security;

/// <summary><c>tutti-bot open</c>: asks the running host for a sign-in link and opens it.</summary>
public static class OpenCommand
{
    public static async Task<int> RunAsync(string dataFolder, bool print)
    {
        string? link;
        try
        {
            await using var pipe = new NamedPipeClientStream(
                ".", PipeName.For(dataFolder), PipeDirection.In, PipeOptions.CurrentUserOnly);
            await pipe.ConnectAsync(5000);
            using var reader = new StreamReader(pipe);
            link = await reader.ReadLineAsync();
        }
        catch (Exception unreachable) when (unreachable is TimeoutException or IOException)
        {
            Console.Error.WriteLine(StartupError.Read(dataFolder) is { } failed
                ? $"Tutti Bot could not start: {failed.Detail}"
                : "Tutti Bot is not running.");
            return 1;
        }

        Console.WriteLine(link);
        if (!print && link is not null)
        {
            Process.Start(new ProcessStartInfo(link) { UseShellExecute = true });
        }

        return 0;
    }
}
