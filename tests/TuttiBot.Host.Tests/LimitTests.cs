using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TuttiBot.Application;
using TuttiBot.Application.Bots;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

/// <summary>What the step and daily limits stop, also across a restart.</summary>
public sealed class LimitTests : HostTest
{
    private const string Told = "I’ve reached today’s limit, so I’ll answer after midnight.";

    private static readonly object More = new { output = new { actions = Array.Empty<object>(), more = true } };

    // Traces to: L2-012
    [Fact]
    public async Task Two_jobs_with_one_call_left_send_only_one()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        Database(host).Execute("UPDATE bots SET daily_calls = 2");
        await host.SendAsync(bot, "First");
        await host.TranscriptAsync(bot, messages => messages.Count == 2);

        // The answer to the next message and the reading of the first ones both want the last call.
        Database(host).Execute("UPDATE conversations SET quiet_since = $long", ("$long", DateTimeOffset.UnixEpoch));
        await Task.WhenAll(host.SendAsync(bot, "Second"), Task.Run(() => host.Clock.Advance(TimeSpan.FromSeconds(61))));
        await Poll.UntilAsync(() => Rows(host, "SELECT CAST(used AS TEXT) FROM call_counts") is ["2"]);
        await Task.Delay(500);
        Assert.Equal(2, (await Tutti.JobsAsync()).GetArrayLength());

        var budget = host.App.Services.GetRequiredService<CallBudget>();
        Database(host).Execute("UPDATE bots SET daily_calls = 3");
        var reserved = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() => budget.TryReserve(bot))));
        Assert.Single(reserved, true);
    }

    // Traces to: L2-012
    [Fact]
    public async Task The_owner_is_told_once_a_day_and_held_messages_are_answered_after_midnight()
    {
        Guid bot;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            Database(first).Execute("UPDATE bots SET daily_calls = 1");
            await first.SendAsync(bot, "First");
            await first.TranscriptAsync(bot, messages => messages.Count == 2);
            await first.SendAsync(bot, "Second");
            await Poll.UntilAsync(() => Said(first).Count == 1);
        }

        await using var host = await SignedInAsync();
        await host.SendAsync(bot, "Third");
        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM wake_ups WHERE state = 'Held'").Count == 2);
        await Task.Delay(300);
        Assert.Equal([Told], Said(host));
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());

        Database(host).Execute("UPDATE bots SET daily_calls = 2");
        await host.PassDayAsync();
        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM wake_ups WHERE state <> 'Done'").Count == 0);
        Assert.Equal(3, (await Tutti.JobsAsync()).GetArrayLength());

        // The next day has its own count, and its own word to the owner.
        await host.SendAsync(bot, "Fourth");
        await Poll.UntilAsync(() => Said(host).Count == 2);
        Assert.Equal([Told, Told], Said(host));
    }

    // Traces to: L2-011
    [Fact]
    public async Task Steps_count_on_after_a_restart_and_the_limit_is_logged()
    {
        await Tutti.ScriptAsync(More, More, More, More, More);
        var crash = new ThrowingCrashPoint("after-step-saved", everyTime: true, after: 2);
        await using (var first = await SignedInAsync(crash))
        {
            var bot = await first.CreateBotAsync();
            Database(first).Execute("UPDATE bots SET steps_per_wake_up = 4");
            await first.SendAsync(bot, "Work it out");
            await crash.Reached.WaitAsync(TimeSpan.FromSeconds(20));
        }

        using var log = new CapturedLog();
        await using var host = await TestHosting.StartAsync(
            new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) }, Tutti.Url, Tutti.Token,
            replace: services => services.AddSingleton<ILoggerProvider>(log));
        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM wake_ups") is ["Done"]);
        await Task.Delay(300);

        Assert.Equal(4, (await Tutti.JobsAsync()).GetArrayLength());
        Assert.Equal(["I stopped here: the step limit was reached."], Said(host));
        var wake = Rows(host, "SELECT id FROM wake_ups")[0];
        Assert.Contains($"Wake-up {wake} stopped: the step limit of 4 was reached", log.Text, StringComparison.OrdinalIgnoreCase);
    }

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private static List<string> Said(RunningHost host) => Rows(host, "SELECT text FROM messages WHERE sender = 'Host' ORDER BY rowid");

    private static List<string> Rows(RunningHost host, string sql) => Database(host).Query(sql, row => row.GetString(0));
}
