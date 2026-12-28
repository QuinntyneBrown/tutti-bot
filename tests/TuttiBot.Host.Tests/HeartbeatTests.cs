using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TuttiBot.Application;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Wake;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class HeartbeatTests : HostTest
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);
    private readonly ScriptedCheck first = new("first");
    private readonly ScriptedCheck second = new("second");
    private readonly CapturedLog log = new();

    // Traces to: L2-004, L2-072
    [Fact]
    [KeyTest]
    public async Task A_heartbeat_with_no_changes_makes_no_model_call()
    {
        await using var host = await StartAsync();
        await host.CreateBotAsync();
        await host.CreateBotAsync("Finch");
        host.App.Services.GetRequiredService<Database>().Execute("UPDATE bots SET status = 'Paused' WHERE name = 'Finch'");
        await Task.Delay(200);
        Assert.Equal(0, first.Runs);

        host.Clock.Advance(Interval);
        await Poll.UntilAsync(() => second.Runs == 1);
        await Task.Delay(200);

        // Once for the active bot, and never for the paused one.
        Assert.Equal((1, 1), (first.Runs, second.Runs));
        Assert.Empty(WakeUps(host));
        Assert.Equal(0, (await Tutti.JobsAsync()).GetArrayLength());

        // A change is what makes the difference.
        first.World = "a price";
        host.Clock.Advance(Interval);
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);
        host.Clock.Advance(Interval);
        await Poll.UntilAsync(() => second.Runs == 3);
        await Task.Delay(200);

        Assert.Equal("first saw a price", Assert.Single(Assert.Single(WakeUps(host)).Changes).Text);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-004
    [Fact]
    public async Task Changes_of_one_run_share_a_wake_up_and_a_failing_check_keeps_its_marker()
    {
        await using var host = await StartAsync();
        var bot = await host.CreateBotAsync();
        await Task.Delay(200);
        (first.World, second.World) = ("one", "two");
        host.Clock.Advance(Interval);
        await Poll.UntilAsync(() => WakeUps(host).Count == 1);
        Assert.Equal(["first saw one", "second saw two"], WakeUps(host)[0].Changes.Select(change => change.Text));

        (first.World, first.Fails, second.World) = ("three", true, "four");
        host.Clock.Advance(Interval);
        await Poll.UntilAsync(() => WakeUps(host).Count == 2);

        Assert.Equal(["second saw four"], WakeUps(host)[1].Changes.Select(change => change.Text));
        var markers = host.App.Services.GetRequiredService<ICheckMarkerStore>();
        Assert.Equal(("one", "four"), (markers.Find(bot, "first"), markers.Find(bot, "second")));
        Assert.Contains("The check first failed", log.Text);

        first.Fails = false;
        host.Clock.Advance(Interval);
        await Poll.UntilAsync(() => WakeUps(host).Count == 3);
        Assert.Equal(["first saw three"], WakeUps(host)[2].Changes.Select(change => change.Text));
    }

    // Traces to: L2-004
    [Theory]
    [InlineData("before-changes-saved", 0)]
    [InlineData("after-changes-saved", 1)]
    public async Task A_stop_around_the_save_neither_loses_nor_repeats_the_change(string point, int saved)
    {
        var crash = new ThrowingCrashPoint(point);
        Guid bot;
        await using (var before = await StartAsync(crash))
        {
            bot = await before.CreateBotAsync();
            await Task.Delay(200);
            first.World = "a price";
            before.Clock.Advance(Interval);
            await crash.Reached.WaitAsync(TimeSpan.FromSeconds(20));
            Assert.Equal(saved, WakeUps(before).Count);
        }

        await using var after = await StartAsync();
        await after.TranscriptAsync(bot, messages => messages.Count == 1);
        await Task.Delay(200);

        Assert.Single(WakeUps(after));
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
    }

    private static List<WakeUp> WakeUps(RunningHost host)
    {
        var store = host.App.Services.GetRequiredService<IWakeStore>();
        return [.. host.App.Services.GetRequiredService<Database>()
            .Query("SELECT id FROM wake_ups ORDER BY rowid", row => row.GetGuid(0)).Select(id => store.Find(id)!)];
    }

    private async Task<RunningHost> StartAsync(ICrashPoint? crash = null)
    {
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(settings, Tutti.Url, Tutti.Token, crash, services =>
        {
            services.AddSingleton<ICheck>(first);
            services.AddSingleton<ICheck>(second);
            services.AddLogging(logging => logging.AddProvider(log));
        });
        await host.SignInAsync();
        return host;
    }
}
