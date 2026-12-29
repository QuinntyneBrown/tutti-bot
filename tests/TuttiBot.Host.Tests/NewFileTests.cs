using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Wake;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class NewFileTests : HostTest, IDisposable
{
    private readonly TempFolder place = new();
    private readonly CapturedLog log = new();

    private string School => Path.Combine(RealPath.Of(place.Path)!, "School");

    public void Dispose()
    {
        place.Dispose();
        log.Dispose();
    }

    // Traces to: L2-005, L2-006
    [Fact]
    public async Task A_settled_file_wakes_the_bot_once_within_2_s()
    {
        await using var host = await SignedInAsync();
        var (bot, other) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
        await WatchAsync(host, bot, "old.txt");
        await Task.Delay(1500); // The watcher has seen the folder and what was in it.

        var file = Path.Combine(School, "letter.txt");
        await File.WriteAllTextAsync(file, "The first half");
        await Task.Delay(600);
        await File.AppendAllTextAsync(file, " and the second");
        var settled = Stopwatch.StartNew();
        await Poll.UntilAsync(() => WakeUps(host).Count == 1);

        Assert.InRange(settled.Elapsed, TimeSpan.FromMilliseconds(900), TimeSpan.FromSeconds(2));
        var wakeUp = Assert.Single(WakeUps(host));
        Assert.Equal((bot, WakeOrigin.Event), (wakeUp.BotId, wakeUp.Origin));
        Assert.Equal(("A new file is in a folder you watch.", file), (Assert.Single(wakeUp.Changes).Text, wakeUp.Changes[0].Outside));
        Assert.NotEqual(other, wakeUp.BotId);

        await File.AppendAllTextAsync(file, " and more");
        host.Clock.Advance(TimeSpan.FromMinutes(6));
        await Task.Delay(1800);
        Assert.Single(WakeUps(host));
    }

    // Traces to: L2-006
    [Fact]
    public async Task Files_added_while_the_host_is_off_are_found_when_it_starts()
    {
        Guid bot;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            await WatchAsync(first, bot, "old.txt");
        }

        Directory.CreateDirectory(Path.Combine(School, "Trip"));
        for (var number = 1; number <= 23; number++)
        {
            await File.WriteAllTextAsync(Path.Combine(School, "Trip", $"photo {number:00}.txt"), "Synthetic");
        }

        await File.WriteAllTextAsync(Path.Combine(School, "notes.txt.crdownload"), "Not finished");
        await File.WriteAllTextAsync(Path.Combine(School, ".hidden"), "Not for the bot");
        await using var host = await SignedInAsync();
        await Poll.UntilAsync(() => WakeUps(host).Count == 1);
        await Task.Delay(1500);

        var changes = Assert.Single(WakeUps(host)).Changes;
        Assert.Equal(21, changes.Count);
        Assert.All(changes.Take(20), change => Assert.StartsWith(Path.Combine(School, "Trip", "photo "), change.Outside));
        Assert.Equal("3 more new files are in the folders you watch.", changes[20].Text);
    }

    // Traces to: L2-006
    [Fact]
    public async Task A_link_that_leads_outside_the_folder_is_ignored_and_logged()
    {
        await using var host = await TestHosting.StartAsync(
            new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) }, Tutti.Url, Tutti.Token,
            replace: services => services.AddLogging(logging => logging.AddProvider(log)));
        await host.SignInAsync();
        var bot = await host.CreateBotAsync();
        await WatchAsync(host, bot, "old.txt");
        var outside = Directory.CreateDirectory(Path.Combine(RealPath.Of(place.Path)!, "Private")).FullName;
        await File.WriteAllTextAsync(Path.Combine(outside, "diary.txt"), "Synthetic");

        if (TestLinks.SupportsFileSymlinks())
        {
            File.CreateSymbolicLink(Path.Combine(School, "diary.txt"), Path.Combine(outside, "diary.txt"));
            Directory.CreateSymbolicLink(Path.Combine(School, "All"), outside);
            File.CreateSymbolicLink(Path.Combine(School, "same.txt"), Path.Combine(School, "old.txt"));
            await Poll.UntilAsync(() => Seen(host) == 3);
        }
        else
        {
            TestLinks.DirectoryLink(Path.Combine(School, "All"), outside);
            TestLinks.DirectoryLink(Path.Combine(School, "AlsoOutside"), outside);
            await Poll.UntilAsync(() => Seen(host) == 3);
        }
        host.Clock.Advance(TimeSpan.FromMinutes(6));
        await Task.Delay(1500);

        Assert.Empty(WakeUps(host));
        Assert.Equal(2, Regex.Count(log.Text, "Ignored .*, which leads outside the folder"));
    }

    private async Task WatchAsync(RunningHost host, Guid bot, string old)
    {
        Directory.CreateDirectory(School);
        await File.WriteAllTextAsync(Path.Combine(School, old), "Here before");
        (await host.Client.PutAsJsonAsync($"/api/bots/{bot}/folders", new { paths = new[] { School } })).EnsureSuccessStatusCode();
    }

    private static int Seen(RunningHost host) =>
        host.App.Services.GetRequiredService<Database>().Query("SELECT COUNT(*) FROM seen_files", row => row.GetInt32(0))[0];

    private static List<WakeUp> WakeUps(RunningHost host) =>
        [.. host.App.Services.GetRequiredService<Database>().Query("SELECT id FROM wake_ups", row => Guid.Parse(row.GetString(0)))
            .Select(id => host.App.Services.GetRequiredService<IWakeStore>().Find(id)!)];
}
