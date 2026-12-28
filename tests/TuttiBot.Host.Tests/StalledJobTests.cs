using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Settings;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class StalledJobTests : HostTest
{
    private const string QueuedNotice =
        "“Think about what to do next” looks stalled: it has waited in the queue for 10 minutes. Tutti says: “No free slot on this computer.” "
        + "You can cancel it on the Jobs screen.";

    // Traces to: L2-005
    [Fact]
    public async Task A_job_queued_for_10_minutes_is_reported_once_with_the_reason()
    {
        await Tutti.WaitAsync(new { reason = "all-busy", message = "No free slot on this computer" });
        await using (var first = await SignedInAsync())
        {
            var bot = await first.CreateBotAsync();
            await first.SendAsync(bot, "Hello");
            await Poll.UntilAsync(() => Rows(first, "SELECT waiting_message FROM engine_requests WHERE waiting_message > ''").Count == 1);
            await PassAsync(first, 9);
            Assert.Empty(Said(first));

            await PassAsync(first, 7);
            await Poll.UntilAsync(() => Said(first).Count == 1);
            Assert.Equal([QueuedNotice], Said(first));
            await PassAsync(first, 20);
            Assert.Single(Said(first));
        }

        await using var host = await SignedInAsync();
        await PassAsync(host, 20);
        Assert.Single(Said(host));
        Assert.Single((await Tutti.JobsAsync()).EnumerateArray());
    }

    // Traces to: L2-005, L2-039
    [Fact]
    public async Task A_bot_hears_of_a_silent_job_it_started_and_not_of_one_with_recent_output()
    {
        await using var host = await SignedInAsync();
        host.App.Services.GetRequiredService<ISettingStore>().Set(SettingKeys.ContainmentCheck, """{"cli":"claude","on":"2026-12-28"}""");
        var bot = await host.CreateBotAsync();
        await Tutti.ScriptAsync(new
        {
            output = new { actions = new[] { new { kind = "research.run", values = new { question = "What does it cost?" }, reason = "Test" } }, more = false },
        });
        await Tutti.HoldAsync("tutti-bot research");
        await host.SendAsync(bot, "Find a synthetic price");
        await Poll.UntilAsync(() => Rows(host, "SELECT job_status FROM engine_requests WHERE purpose = 'Research'") is ["Running"]);

        await PassAsync(host, 28);
        Printed(host);
        await PassAsync(host, 28);
        Assert.Equal(["Message"], Origins(host));

        await PassAsync(host, 10);
        await Poll.UntilAsync(() => Origins(host) is ["Message", "Timer"]);
        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM wake_ups WHERE origin = 'Timer'") is ["Done"]);
        var prompt = (await Tutti.JobsAsync()).EnumerateArray().Last().GetProperty("draft").GetProperty("prompt").GetString()!;
        Assert.Contains("A job you started looks stalled: it has printed nothing for 30 minutes.", prompt);
        Assert.Contains("Job: Research: What does it cost?", prompt);
        await PassAsync(host, 40);
        Assert.Equal(["Message", "Timer"], Origins(host));
        Assert.Empty(Said(host));
    }

    // Traces to: L2-005
    [Fact]
    public async Task Nothing_is_called_stalled_while_Tutti_does_not_answer()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.HoldAsync();
        await host.SendAsync(bot, "Hello");
        await Poll.UntilAsync(() => Rows(host, "SELECT job_status FROM engine_requests") is ["Running"]);
        await Tutti.StopAsync();
        await Poll.UntilAsync(() => host.App.Services.GetRequiredService<Application.Engine.EngineStatus>().State == Application.Engine.EngineState.Unreachable);

        await PassAsync(host, 45);

        Assert.Empty(Said(host));
    }

    /// <summary>As if the job had printed a line just now.</summary>
    private static void Printed(RunningHost host) => Database(host).Execute(
        "UPDATE engine_requests SET last_output_at = $now WHERE purpose = 'Research'", ("$now", host.Clock.GetUtcNow()));

    /// <summary>In steps shorter than a heartbeat, as time passes.</summary>
    private static async Task PassAsync(RunningHost host, int minutes)
    {
        for (var left = minutes; left > 0; left -= 2)
        {
            host.Clock.Advance(TimeSpan.FromMinutes(Math.Min(left, 2)));
            await Task.Delay(120);
        }
    }

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private static List<string> Origins(RunningHost host) => Rows(host, "SELECT origin FROM wake_ups ORDER BY rowid");

    private static List<string> Said(RunningHost host) => Rows(host, "SELECT text FROM messages WHERE sender = 'Host' ORDER BY rowid");

    private static List<string> Rows(RunningHost host, string sql) => Database(host).Query(sql, row => row.GetString(0));
}
