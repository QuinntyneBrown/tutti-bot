using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class OutageTests : HostTest
{
    // Traces to: L2-058, L2-072
    [Fact]
    [FailureRow("Tutti is stopped")]
    public async Task An_outage_is_reported_once_and_the_job_is_created_once_after_it()
    {
        await using var host = await SignedInAsync();
        var (scout, finch) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
        Assert.Empty(await ConditionsAsync(host));
        await Tutti.StopAsync();

        await host.SendAsync(scout, "One");
        await Poll.UntilAsync(async () => await ConditionsAsync(host)
            is ["Tutti is stopped. 1 job is kept unsent and will be sent once. It is tried again by itself."]);
        await host.SendAsync(finch, "Two");
        await Poll.UntilAsync(async () => await ConditionsAsync(host)
            is ["Tutti is stopped. 2 jobs are kept unsent and will be sent once. It is tried again by itself."]);

        await Tutti.ResumeAsync();
        host.Clock.Advance(TimeSpan.FromMinutes(5));
        await host.TranscriptAsync(scout, messages => messages.Count == 2);
        await host.TranscriptAsync(finch, messages => messages.Count == 2);
        Assert.Empty(await ConditionsAsync(host));
        Assert.Equal(2, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-058
    [Fact]
    public async Task Each_retry_waits_twice_as_long_and_sends_the_same()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        int[] waits = [5, 10, 20, 40, 80, 160, 300, 300];
        for (var fault = 0; fault < waits.Length; fault++)
        {
            await Tutti.FaultAsync(new { kind = "status", status = fault % 2 == 0 ? 502 : 503 });
        }

        await host.SendAsync(bot, "Hello");
        for (var failure = 1; failure <= waits.Length; failure++)
        {
            await Poll.UntilAsync(() => Saved(host).Failures == failure);
            var left = Saved(host).Next - host.Clock.GetUtcNow();
            Assert.InRange(left.TotalSeconds, waits[failure - 1] - 3, waits[failure - 1]);
            host.Clock.Advance(left);
        }

        await host.TranscriptAsync(bot, messages => messages.Count == 2);
        var sent = (await Tutti.RequestsAsync()).EnumerateArray()
            .Where(call => call.GetProperty("method").GetString() == "POST" && call.GetProperty("path").GetString() == "/api/jobs").ToList();
        Assert.Equal(waits.Length + 1, sent.Count);
        Assert.Single(sent.Select(call => call.GetProperty("headers").GetProperty("idempotency-key").GetString()).Distinct());
        Assert.Single(sent.Select(call => call.GetProperty("body").GetRawText()).Distinct());
    }

    // Traces to: L2-058
    [Fact]
    public async Task A_job_that_Tutti_was_doing_is_named_too_and_an_idle_bot_shows_nothing()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.HoldAsync();
        await host.SendAsync(bot, "Hello");
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()) is var jobs && jobs.GetArrayLength() == 1);
        await Poll.UntilAsync(() => Database(host).Query("SELECT 1 FROM engine_requests WHERE state = 'Accepted'", row => 1).Count == 1);

        await Tutti.StopAsync();
        await Poll.UntilAsync(async () =>
        {
            host.Clock.Advance(TimeSpan.FromSeconds(30));
            return await ConditionsAsync(host) is ["Tutti is stopped. The jobs it has are read again as soon as it answers."];
        });

        await Tutti.ReleaseAsync();
        await Tutti.ResumeAsync();
        await Poll.UntilAsync(async () =>
        {
            host.Clock.Advance(TimeSpan.FromSeconds(30));
            return (await ConditionsAsync(host)).Count == 0;
        });
        Assert.Equal(2, (await host.TranscriptAsync(bot, messages => messages.Count == 2)).Count);
    }

    private static async Task<List<string>> ConditionsAsync(RunningHost host) =>
        [.. (await host.Client.GetFromJsonAsync<JsonElement>("/api/status")).EnumerateArray()
            .Where(condition => condition.GetProperty("kind").GetString() == "tutti")
            .Select(condition => condition.GetProperty("text").GetString()!)];

    private static (int Failures, DateTimeOffset Next) Saved(RunningHost host) => Database(host).Query(
        "SELECT send_failures, next_try_at FROM engine_requests",
        row => (row.GetInt32(0), row.IsDBNull(1) ? default : Infrastructure.Data.Database.Time(row.GetString(1)))).SingleOrDefault();

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();
}
