using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Infrastructure.Data;

namespace TuttiBot.Testing;

/// <summary>
/// Copies what is saved at the named boundary, as a computer that loses power there would leave it, and from then on
/// stops all work at every boundary. The next host starts on the copy.
/// </summary>
/// <param name="copy">The data folder that the copy makes.</param>
/// <param name="after">How often the boundary is passed first.</param>
public sealed class CrashInjector(string at, string copy, int after = 0) : ICrashPoint
{
    private readonly Lock one = new();
    private readonly TaskCompletionSource reached = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int passed;

    public bool Dead => reached.Task.IsCompleted;

    /// <summary>The host whose state is copied, once it runs.</summary>
    public RunningHost? Host { get; set; }

    public void Reach(string name)
    {
        lock (one)
        {
            if (!Dead && name == at && passed++ >= after)
            {
                Copy();
                reached.SetResult();
            }

            if (Dead)
            {
                throw new InvalidOperationException($"Stopped at {at}.");
            }
        }
    }

    private void Copy()
    {
        var services = Host!.App.Services;
        Directory.CreateDirectory(copy);
        services.GetRequiredService<Database>().Execute("VACUUM INTO $file", ("$file", Path.Combine(copy, "tutti-bot.db")));
        var files = new DirectoryInfo(Path.Combine(services.GetRequiredService<DataFolder>().Path, "action-files"));
        foreach (var file in files.Exists ? files.GetFiles("*", SearchOption.AllDirectories) : [])
        {
            var to = Path.Combine(copy, "action-files", Path.GetRelativePath(files.FullName, file.FullName));
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            file.CopyTo(to);
        }
    }
}
