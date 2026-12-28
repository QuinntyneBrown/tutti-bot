using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class WakeQueueTests : HostTest
{
    // Traces to: L2-007, L2-057, L2-013
    [Fact]
    [FailureRow("Host restarts")]
    public async Task Saved_wake_ups_are_queued_in_saved_order_at_start()
    {
        string[] said = ["First thing", "Second thing", "Third thing"];
        Guid bot;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            await Tutti.HoldAsync();
            foreach (var text in said)
            {
                await first.SendAsync(bot, text);
            }

            // Each was saved before the answer to it, and the second waits for the first.
            await Poll.UntilAsync(() => Wakes(first).SequenceEqual(["First thing|Handling", "Second thing|Pending", "Third thing|Pending"]));
        }

        await Tutti.ReleaseAsync();
        await using (var second = await SignedInAsync())
        {
            await Poll.UntilAsync(() => Wakes(second).All(wake => wake.EndsWith("|Done", StringComparison.Ordinal)));
            Assert.Equal(said, Handled(second));
        }

        // Handled ones are not taken up again.
        await using var third = await SignedInAsync();
        await Task.Delay(300);
        Assert.Equal(said, Handled(third));
        Assert.Equal(3, (await Tutti.JobsAsync()).GetArrayLength());
        Assert.Equal(6, (await third.TranscriptAsync(bot, _ => true)).Count);
    }

    // Traces to: L2-007
    [Fact]
    public async Task Bots_do_not_wait_for_each_other()
    {
        await using var host = await SignedInAsync();
        var (scout, finch) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
        await Tutti.HoldAsync();
        await host.SendAsync(scout, "Scout's first");
        await host.SendAsync(scout, "Scout's second");
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);

        await host.SendAsync(finch, "Finch's first");

        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 2);
        Assert.Equal(["Scout's first|Handling", "Scout's second|Pending", "Finch's first|Handling"], Wakes(host));
    }

    // Traces to: L2-007
    [Fact]
    public async Task A_wake_up_that_failed_is_tried_again_and_holds_up_no_other()
    {
        var crash = new ThrowingCrashPoint("after-step-saved");
        await using var host = await SignedInAsync(crash);
        var (scout, finch) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
        await host.SendAsync(scout, "Breaks once");
        await crash.Reached.WaitAsync(TimeSpan.FromSeconds(20));

        await host.SendAsync(finch, "Works");
        await host.SendAsync(scout, "Works too");

        await host.TranscriptAsync(finch, messages => messages.Count == 2);
        await host.TranscriptAsync(scout, messages => messages.Count == 3);
        Assert.Equal("Breaks once|Handling", Wakes(host)[0]);

        host.Clock.Advance(TimeSpan.FromMinutes(1));

        await host.TranscriptAsync(scout, messages => messages.Count == 4);
        await Poll.UntilAsync(() => Wakes(host)[0] == "Breaks once|Done");
        // The step that was saved is not thought through again.
        Assert.Equal(3, (await Tutti.JobsAsync()).GetArrayLength());
    }

    private static List<string> Wakes(RunningHost host) =>
        Rows(host, "SELECT m.text || '|' || w.state FROM wake_ups w JOIN messages m ON m.id = w.message_id ORDER BY w.rowid");

    /// <summary>What the wake-ups were about, in the order they were thought through.</summary>
    private static List<string> Handled(RunningHost host) => Rows(
        host, "SELECT m.text FROM wake_steps s JOIN wake_ups w ON w.id = s.wake_up_id JOIN messages m ON m.id = w.message_id ORDER BY s.rowid");

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
