using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ReplyDelayTests : HostTest
{
    // Traces to: L2-070
    [Fact]
    public async Task The_host_share_of_100_replies_is_at_most_one_second_at_the_95th_percentile()
    {
        await using var host = await SignedInAsync();
        await Task.WhenAll(Enumerable.Range(0, 5).Select(async number =>
        {
            var bot = await host.CreateBotAsync($"Scout {number}");
            for (var sent = 1; sent <= 20; sent++)
            {
                await host.SendAsync(bot, $"Question {sent}");
                await host.TranscriptAsync(bot, messages => messages.Count == 2 * sent);
            }
        }));

        var latency = await LatencyAsync(host);

        Assert.Equal(100, latency.GetProperty("replies").GetInt32());
        Assert.InRange(Figure(latency, "host", "p95Ms"), 0, 1000);
        foreach (var part in new[] { "queued", "run", "host", "total" })
        {
            Assert.InRange(Figure(latency, part, "medianMs"), 0, Figure(latency, part, "p95Ms"));
        }

        Assert.Equal(20_000, latency.GetProperty("medianTargetMs").GetInt64());
        Assert.Equal(60_000, latency.GetProperty("p95TargetMs").GetInt64());
        Assert.False(latency.GetProperty("measured").GetBoolean());
    }

    // Traces to: L2-070
    [Fact]
    public async Task Each_reply_records_the_time_queued_run_and_spent_in_the_host()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.WaitAsync(new { reason = "all-busy", message = "Every computer is busy" });
        await host.SendAsync(bot, "Hello");
        await Task.Delay(700);
        await Tutti.HoldAsync();
        await Tutti.WaitAsync(null);
        await Task.Delay(700);
        await Tutti.ReleaseAsync();
        await host.TranscriptAsync(bot, messages => messages.Count == 2);

        var latency = await LatencyAsync(host);

        var queued = Figure(latency, "queued", "medianMs");
        var run = Figure(latency, "run", "medianMs");
        Assert.InRange(queued, 300, 5000);
        Assert.InRange(run, 300, 5000);

        // The test's clock moves in steps of about 50 ms, and Tutti's with the real time.
        Assert.InRange(Figure(latency, "total", "medianMs") - queued - run - Figure(latency, "host", "medianMs"), -100, 2);
    }

    // Traces to: L2-070
    [Fact]
    [FailureRow("Host restarts")]
    public async Task A_stop_just_after_the_reply_leaves_exactly_one_timing()
    {
        var crash = new ThrowingCrashPoint("after-reply");
        Guid bot;
        await using (var first = await SignedInAsync(crash))
        {
            bot = await first.CreateBotAsync();
            await first.SendAsync(bot, "Hello");
            await crash.Reached.WaitAsync(TimeSpan.FromSeconds(20));
        }

        await using var second = await SignedInAsync();
        await second.TranscriptAsync(bot, messages => messages.Count == 2);
        await Task.Delay(300);

        Assert.Equal(1, (await LatencyAsync(second)).GetProperty("replies").GetInt32());
    }

    // Traces to: L2-070
    [Fact]
    public async Task A_reply_without_a_start_time_is_left_out_of_the_queue_figures()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var empty = await LatencyAsync(host);
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("total").ValueKind);

        host.App.Services.GetRequiredService<Database>().Execute(
            "INSERT INTO reply_timings (message_id, bot_id, queued_ms, run_ms, host_ms, total_ms) "
            + "VALUES ($first, $bot, NULL, NULL, 40, 9000), ($second, $bot, 100, 200, 60, 360)",
            ("$bot", bot), ("$first", Guid.NewGuid()), ("$second", Guid.NewGuid()));
        var latency = await LatencyAsync(host);

        Assert.Equal(2, latency.GetProperty("replies").GetInt32());
        Assert.Equal(100, Figure(latency, "queued", "p95Ms"));
        Assert.Equal(9000, Figure(latency, "total", "p95Ms"));
        Assert.Equal(360, Figure(latency, "total", "medianMs"));
    }

    private static long Figure(JsonElement latency, string part, string figure) =>
        latency.GetProperty(part).GetProperty(figure).GetInt64();

    private static Task<JsonElement> LatencyAsync(RunningHost host) =>
        host.Client.GetFromJsonAsync<JsonElement>("/api/diagnostics/latency");
}
