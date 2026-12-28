using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class FollowStreamTests : HostTest
{
    // Traces to: L2-030
    [Fact]
    public async Task A_dropped_stream_resumes_from_the_last_event_id()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.HoldAsync();
        await Tutti.WaitAsync(new { reason = "no-computer", message = "No computer is free" });
        await host.SendAsync(bot, "Hello");
        await Poll.UntilAsync(() => LastEvent(host) is not null);
        var seen = LastEvent(host);

        // Tutti stops, which drops the stream, and a computer takes the job before it is back.
        await Tutti.StopAsync();
        await Tutti.WaitAsync(null);
        await Tutti.ResumeAsync();
        await Poll.UntilAsync(() => Jobs(host) is ["Running"]);

        Assert.Equal([null, seen], await StreamsAsync());
        await Tutti.ReleaseAsync();
        Assert.Equal("Scripted reply to: Hello", (await host.TranscriptAsync(bot, messages => messages.Count == 2))[1].Text);
        await Task.Delay(300);
        Assert.Equal(2, (await host.TranscriptAsync(bot, _ => true)).Count);
    }

    // Traces to: L2-030
    [Fact]
    public async Task A_status_is_saved_within_two_seconds_and_a_quiet_job_is_not_polled()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.WaitAsync(new { reason = "no-computer", message = "No computer is free" });
        await host.SendAsync(bot, "Hello");
        await Poll.UntilAsync(async () => await StreamsAsync() is [null]);
        await Poll.UntilAsync(() => Jobs(host) is ["Queued"]);
        var calls = (await CallsAsync()).Count;
        await Task.Delay(300);
        Assert.Equal(calls, (await CallsAsync()).Count);

        await Tutti.HoldAsync();
        await Tutti.WaitAsync(null);
        await Tutti.ReleaseAsync();
        var began = DateTimeOffset.UtcNow;
        await Poll.UntilAsync(() => Jobs(host)[0] == "Succeeded");

        Assert.InRange(DateTimeOffset.UtcNow - began, TimeSpan.Zero, TimeSpan.FromSeconds(2));
    }

    // Traces to: L2-030
    [Fact]
    public async Task With_25_jobs_20_have_a_stream_and_the_rest_are_polled()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.HoldAsync();
        var planner = host.App.Services.GetRequiredService<RequestPlanner>();
        for (var i = 0; i < 25; i++)
        {
            planner.Plan(new(bot, RequestPurpose.General, $"Synthetic job {i}"));
        }

        await Poll.UntilAsync(() => Jobs(host).Count(job => job == "Running") == 25);
        await Poll.UntilAsync(async () => (await StreamsAsync()).Select((_, i) => i).Count() >= JobStreamSet.Most);

        var streamed = (await CallsAsync()).Where(call => call.EndsWith("/events", StringComparison.Ordinal)).Distinct().ToList();
        Assert.Equal(20, streamed.Count);
        Assert.Contains("/api/jobs?status=active&limit=200", await CallsAsync());

        await Tutti.ReleaseAsync();
        await Poll.UntilAsync(() => Jobs(host).All(job => job == "Succeeded"));
    }

    // Traces to: L2-030, L2-061
    [Fact]
    public async Task After_a_restart_the_stream_goes_on_where_it_was()
    {
        await Tutti.HoldAsync();
        Guid bot;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            await first.SendAsync(bot, "Hello");
            await Poll.UntilAsync(() => Jobs(first) is ["Running"]);
        }

        await using var second = await SignedInAsync();
        await Poll.UntilAsync(async () => (await StreamsAsync()) is [null, not null]);
        await Tutti.ReleaseAsync();

        Assert.Equal(2, (await second.TranscriptAsync(bot, messages => messages.Count == 2)).Count);
    }

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private static string? LastEvent(RunningHost host) => Database(host)
        .Query("SELECT last_event_id FROM engine_requests", row => row.IsDBNull(0) ? null : row.GetString(0)).SingleOrDefault();

    private static List<string> Jobs(RunningHost host) =>
        Database(host).Query("SELECT job_status FROM engine_requests ORDER BY rowid", row => row.GetString(0));

    private async Task<List<string>> CallsAsync() =>
        [.. (await Tutti.RequestsAsync()).EnumerateArray().Select(call => call.GetProperty("path").GetString()!)];

    /// <summary>The Last-Event-ID of each stream opened so far.</summary>
    private async Task<List<string?>> StreamsAsync() =>
        [.. (await Tutti.RequestsAsync()).EnumerateArray()
            .Where(call => call.GetProperty("path").GetString()!.EndsWith("/events", StringComparison.Ordinal))
            .Select(call => call.GetProperty("headers").TryGetProperty("last-event-id", out var id) ? id.GetString() : null)];
}
