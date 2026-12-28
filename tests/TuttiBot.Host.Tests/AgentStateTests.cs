using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Changes;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class AgentStateTests : HostTest
{
    private const string SignedOut = "Claude Code is signed out on this computer. Sign in to continue.";
    private const string AtLimit = "Claude Code usage limit reached. Resets at 17:00.";
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);
    private readonly ScriptedCheck check = new("prices");

    // Traces to: L2-059, L2-072
    [Fact]
    [FailureRow("Agent CLI is signed out or at its limit")]
    public async Task While_signed_out_no_proactive_job_is_sent_and_messages_are_kept()
    {
        await using var host = await StartAsync();
        var (scout, finch) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
        await Tutti.WaitAsync(new { reason = "agent-signed-out", message = SignedOut });
        await host.SendAsync(scout, "Hello");
        await Poll.UntilAsync(async () => await ConditionAsync(host)
            == $"Tutti says: “{SignedOut}” Proactive work is paused. Your messages are saved.");

        check.World = "a price";
        host.Clock.Advance(Interval);
        await host.SendAsync(scout, "Are you there?");
        host.Clock.Advance(Interval);
        await Task.Delay(400);

        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
        Assert.Equal(["Message", "Message"], Origins(host));
        Assert.Contains(SignedOut, await host.Client.GetStringAsync($"/api/bots/{scout}/messages"));

        // The owner signs in, so the job that waited runs, and what was found meanwhile wakes each bot once.
        await Tutti.WaitAsync(null);
        await host.TranscriptAsync(scout, messages => messages.Count >= 4);
        // In steps, as a bot's heartbeats are counted from when the host first saw it.
        await Poll.UntilAsync(() =>
        {
            host.Clock.Advance(TimeSpan.FromMinutes(1));
            return Origins(host).Count(origin => origin == "Timer") == 2;
        });
        await host.TranscriptAsync(finch, messages => messages.Count == 1);
        Assert.Null(await ConditionAsync(host));
    }

    // Traces to: L2-059
    [Fact]
    public async Task A_limit_ends_by_its_time_and_holds_a_wake_up_that_was_saved_before()
    {
        await using var host = await StartAsync();
        var (scout, finch) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
        await Tutti.WaitAsync(new { reason = "agent-limit", message = AtLimit, until = host.Clock.GetUtcNow() + TimeSpan.FromMinutes(20) });
        await host.SendAsync(scout, "Hello");
        await Poll.UntilAsync(async () => await ConditionAsync(host)
            == $"Tutti says: “{AtLimit}” Proactive work resumes then. Your messages are saved.");
        var wake = new Domain.Wake.WakeUp(
            Guid.NewGuid(), finch, Domain.Wake.WakeOrigin.Event, Domain.Wake.WakeState.Pending, "test", host.Clock.GetUtcNow())
        {
            Changes = [new("prices", "a price")],
        };
        host.App.Services.GetRequiredService<ICheckMarkerStore>().Save(finch, wake, new Dictionary<string, CheckResult>());
        host.App.Services.GetRequiredService<Application.Wake.WakeQueue>().Enqueue(wake);
        await Poll.UntilAsync(() => Database(host).Query("SELECT held_reason FROM wake_ups WHERE state = 'Held'", row => row.GetString(0)) is ["AgentPaused"]);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());

        host.Clock.Advance(TimeSpan.FromMinutes(21));

        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 2);
    }

    // Traces to: L2-059
    [Fact]
    public async Task Three_failures_in_a_row_pause_for_an_hour_with_the_summary()
    {
        const string Summary = "The agent exited before writing its output.";
        var failed = new { status = "Failed", summary = Summary };
        await Tutti.ScriptAsync(failed, failed, failed, failed);
        await using var host = await StartAsync();
        var bot = await host.CreateBotAsync();
        await host.SendAsync(bot, "One");
        await host.TranscriptAsync(bot, messages => messages.Count == 2);
        Assert.Contains($"Tutti says: “{Summary}”", await TextAsync(host, bot));
        Assert.Null(await ConditionAsync(host));

        await host.SendAsync(bot, "Two");
        await host.TranscriptAsync(bot, messages => messages.Count == 4);
        await Poll.UntilAsync(async () => await ConditionAsync(host) == $"The last 3 jobs failed: “{Summary}” Proactive work is paused.");
        check.World = "a price";
        host.Clock.Advance(Interval);
        await Task.Delay(300);
        Assert.Equal(["Message", "Message"], Origins(host));

        host.Clock.Advance(TimeSpan.FromMinutes(56));
        await Poll.UntilAsync(() => Origins(host) is ["Message", "Message", "Timer"]);
        Assert.Null(await ConditionAsync(host));
    }

    private async Task<RunningHost> StartAsync()
    {
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(settings, Tutti.Url, Tutti.Token, replace: services => services.AddSingleton<ICheck>(check));
        await host.SignInAsync();
        return host;
    }

    private static async Task<string?> ConditionAsync(RunningHost host) =>
        (await host.Client.GetFromJsonAsync<JsonElement>("/api/status")).EnumerateArray()
            .Where(condition => condition.GetProperty("kind").GetString() == "agent")
            .Select(condition => condition.GetProperty("text").GetString()).SingleOrDefault();

    private static async Task<string> TextAsync(RunningHost host, Guid bot) =>
        (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/messages")).GetProperty("reply").GetProperty("detail").GetString()!;

    private static List<string> Origins(RunningHost host) =>
        Database(host).Query("SELECT origin FROM wake_ups ORDER BY rowid", row => row.GetString(0));

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();
}
