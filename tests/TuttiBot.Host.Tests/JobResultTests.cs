using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Research;
using TuttiBot.Domain.Engine;
using TuttiBot.Host;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class JobResultTests : HostTest
{
    private readonly RecordingResultHandler handler = new();

    // Traces to: L2-030
    [Fact]
    public async Task A_job_that_ended_while_the_host_was_stopped_is_handled_once()
    {
        await Tutti.HoldAsync();
        Guid id;
        await using (var first = await StartAsync())
        {
            id = await AddAsync(first);
            await UntilAsync(() => Find(first, id).State == RequestState.Accepted);
        }

        await Tutti.ReleaseAsync();
        Assert.Equal("Succeeded", (await Tutti.JobsAsync())[0].GetProperty("status").GetString());

        await using var second = await StartAsync();
        await UntilAsync(() => HandledAt(second, id) is not null);
        var at = HandledAt(second, id);
        await FollowAgainAsync(second);
        Store(second).MarkHandled(id, second.Clock.GetUtcNow().AddDays(1));

        var handled = Assert.Single(handler.Handled);
        Assert.Equal((id, RequestState.Succeeded), (handled.Id, handled.State));
        Assert.Equal("""{"summary":"Found"}""", handled.Result);
        Assert.Equal(at, HandledAt(second, id));
    }

    // Traces to: L2-028
    [Fact]
    public async Task Output_that_fails_the_schema_is_a_failure_although_Tutti_says_Succeeded()
    {
        await using var host = await StartAsync();
        var id = await AddAsync(host, new { summary = 1 });
        await UntilAsync(() => handler.Handled.Count == 1);

        // It was asked for once more, and that answer did not fit either.
        var handled = Assert.Single(handler.Handled);
        Assert.Equal(id, handled.RetryOf);
        Assert.Equal((RequestState.Failed, JobStatus.Succeeded), (handled.State, handled.JobStatus));
        Assert.Null(handled.Result);
        Assert.Equal(RequestState.Failed, Find(host, id).State);
    }

    // Traces to: L2-030
    [Fact]
    public async Task A_stop_between_the_result_and_the_handling_handles_it_after_restart()
    {
        var crash = new ThrowingCrashPoint("before-handling", everyTime: true);
        Guid id;
        await using (var first = await StartAsync(crash))
        {
            id = await AddAsync(first);
            await crash.Reached.WaitAsync(TimeSpan.FromSeconds(20));
            Assert.Equal(RequestState.Succeeded, Find(first, id).State);
            Assert.Null(HandledAt(first, id));
        }

        Assert.Empty(handler.Handled);
        await using var second = await StartAsync();
        await UntilAsync(() => HandledAt(second, id) is not null);
        await FollowAgainAsync(second);

        Assert.Equal(id, Assert.Single(handler.Handled).Id);
    }

    // Traces to: L2-030
    [Fact]
    public async Task An_older_status_moves_no_saved_state_back_and_the_result_is_handled_once()
    {
        await Tutti.WaitAsync(new { reason = "no-computer", message = "No computer is free" });
        await using var host = await StartAsync();
        var id = await AddAsync(host);
        await UntilAsync(() => Find(host, id).State == RequestState.Accepted);
        Assert.Equal("Queued", (await Tutti.JobsAsync())[0].GetProperty("status").GetString());
        // Running is saved, as an earlier report would leave it, so that Queued is an older status.
        // It takes the way of every report, so that one arriving at the same moment cannot write over it.
        host.App.Services.GetRequiredService<JobUpdates>().Change(id, saved => saved with { JobStatus = JobStatus.Running });
        await FollowAgainAsync(host);
        Assert.Equal(JobStatus.Running, Find(host, id).JobStatus);

        await Tutti.WaitAsync(new { });
        await UntilAsync(() => HandledAt(host, id) is not null);
        await FollowAgainAsync(host);

        Assert.Equal((RequestState.Succeeded, JobStatus.Succeeded), (Find(host, id).State, Find(host, id).JobStatus));
        Assert.Equal(id, Assert.Single(handler.Handled).Id);
    }

    // Traces to: L2-030
    [Fact]
    public async Task A_handler_that_throws_is_tried_again_and_holds_back_no_other_request()
    {
        await using var host = await StartAsync();
        await Tutti.HoldAsync();
        var failing = await AddAsync(host);
        handler.FailFor = failing;
        var other = await AddAsync(host);
        await Tutti.ReleaseAsync();
        await UntilAsync(() => HandledAt(host, other) is not null && handler.Failures >= 2);

        Assert.Null(HandledAt(host, failing));
        handler.FailFor = null;
        await UntilAsync(() => HandledAt(host, failing) is not null);
        await FollowAgainAsync(host);

        Assert.Equal([other, failing], handler.Handled.Select(request => request.Id));
    }

    private async Task<RunningHost> StartAsync(ICrashPoint? crash = null)
    {
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(
            settings, Tutti.Url, Tutti.Token, crash, services =>
            {
                // In place of the real handler of research.
                services.Remove(services.Single(service => service.ImplementationType == typeof(ResearchResultHandler)));
                services.AddSingleton<IJobResultHandler>(handler);
            });
        await host.SignInAsync();
        return host;
    }

    /// <summary>Saves a research request, as a later job type will, for the sender to send.</summary>
    private async Task<Guid> AddAsync(RunningHost host, object? output = null)
    {
        await Tutti.ScriptAsync(new { output = output ?? new { summary = "Found" } });
        var bot = await host.CreateBotAsync($"Scout {Guid.NewGuid():N}"[..20]);
        var id = Guid.NewGuid();
        var body = new JsonObject
        {
            ["kind"] = "custom",
            ["title"] = $"tutti-bot research {id:N}",
            ["prompt"] = "Research a synthetic price",
            ["output"] = new JsonObject { ["format"] = "json", ["schema"] = JsonNode.Parse(RecordingResultHandler.Schema) },
            // Nothing listens here: it only makes the double run the job without being asked.
            ["callback"] = new JsonObject { ["url"] = "http://127.0.0.1:9/", ["secret"] = new string('a', 64) },
        };
        Store(host).Add(new EngineRequest(
            id, bot, RequestPurpose.Research, body.ToJsonString(), id.ToString("N"), RequestState.Saved, Guid.NewGuid(), 1, 1));
        return id;
    }

    private static IEngineRequestStore Store(RunningHost host) =>
        host.App.Services.GetRequiredService<IEngineRequestStore>();

    private static EngineRequest Find(RunningHost host, Guid id) => Store(host).Find(id)!;

    private static string? HandledAt(RunningHost host, Guid id) => host.App.Services.GetRequiredService<Database>().Query(
        "SELECT handled_at FROM engine_requests WHERE id = $id", row => row.IsDBNull(0) ? null : row.GetString(0),
        ("$id", id)).Single();

    // A further round of following, beside those the host runs by itself.
    private static Task FollowAgainAsync(RunningHost host) =>
        host.App.Services.GetRequiredService<EngineFollower>().FollowAsync(default);

    private static async Task UntilAsync(Func<bool> holds)
    {
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (!holds())
        {
            await Task.Delay(50, patience.Token);
        }
    }
}
