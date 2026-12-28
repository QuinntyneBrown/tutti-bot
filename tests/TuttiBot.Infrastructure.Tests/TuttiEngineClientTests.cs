using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Secrets;
using TuttiBot.Application.Settings;
using TuttiBot.Domain.Engine;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Infrastructure.Engine;
using TuttiBot.Testing;

namespace TuttiBot.Infrastructure.Tests;

public sealed class TuttiEngineClientTests : IAsyncLifetime
{
    private const string Body = """{"kind":"custom","title":"tutti-bot think 1","prompt":"Say hello.","localOnly":true}""";
    private readonly TempFolder folder = new();
    private readonly InMemorySecretStore secrets = new();
    private TuttiDoubleProcess tutti = null!;
    private Database database = null!;
    private TuttiEngineClient client = null!;

    public async Task InitializeAsync()
    {
        tutti = await TuttiDoubleProcess.StartAsync();
        database = new Database(new DataFolder(folder.Path));
        new MigrationRunner(database).Run();
        var settings = new SqliteSettingStore(database);
        settings.Set(SettingKeys.EngineAddress, tutti.Url.ToString());
        secrets.Set(SecretNames.TuttiToken, tutti.Token);
        client = new TuttiEngineClient(new HttpClient(), settings, secrets);
    }

    public async Task DisposeAsync()
    {
        await tutti.DisposeAsync();
        database.Dispose();
        folder.Dispose();
    }

    // Traces to: L2-027
    [Fact]
    public async Task It_signs_in_with_the_token_from_the_credential_store() =>
        Assert.Equal("Test client", (await client.GetClientAsync(default)).Name);

    // Traces to: L2-029
    [Fact]
    public async Task The_same_key_and_body_give_the_same_job_also_after_a_lost_reply()
    {
        await tutti.FaultAsync(new { kind = "lose-reply" });
        await Assert.ThrowsAsync<EngineUnavailableException>(() => client.CreateJobAsync(Body, "key-1", default));

        var again = await client.CreateJobAsync(Body, "key-1", default);

        Assert.True(again.Deduplicated);
        Assert.Equal(1, (await tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-030
    [Fact]
    public async Task It_reads_lists_cancels_and_follows_jobs()
    {
        await tutti.HoldAsync();
        var created = await client.CreateJobAsync(Body, "key-2", default);

        Assert.Equal(JobStatus.Running, (await client.GetJobAsync(created.JobId, default)).Status);
        Assert.Equal(created.JobId, Assert.Single(await client.ListActiveAsync(default)).JobId);
        Assert.Equal(created.JobId, Assert.Single(await client.FindJobsAsync("think 1", default)).JobId);

        await client.CancelJobAsync(created.JobId, default);
        var events = new List<JobEvent>();
        await foreach (var one in client.FollowAsync(created.JobId, null, default))
        {
            events.Add(one);
        }

        Assert.Equal("end", events[^1].Type);
        Assert.Contains(events, one => one.Type == "status" && one.Data.Contains("Cancelled"));
    }

    // Traces to: L2-027
    [Fact]
    public async Task A_run_calls_only_routes_of_the_client_API_and_any_other_is_named()
    {
        await client.GetClientAsync(default);
        await tutti.HoldAsync();
        var job = (await client.CreateJobAsync(Body, "key-5", default)).JobId;
        await client.FindJobsAsync("think", default);
        await client.ListActiveAsync(default);
        await client.GetJobAsync(job, default);
        await client.CancelJobAsync(job, default);
        await foreach (var _ in client.FollowAsync(job, null, default))
        {
        }

        Assert.Empty(await tutti.UndocumentedAsync());
        var other = await TuttiDoubleProcess.StartAsync();
        using var http = new HttpClient { BaseAddress = other.Url, DefaultRequestHeaders = { { "Authorization", $"Bearer {other.Token}" } } };
        using var refused = await http.GetAsync("api/nodes");
        Assert.Equal(System.Net.HttpStatusCode.Forbidden, refused.StatusCode);
        await Assert.ThrowsAsync<InvalidOperationException>(async () => await other.DisposeAsync());
    }

    // Traces to: L2-058
    [Theory]
    [InlineData(429, EngineState.Unreachable)]
    [InlineData(502, EngineState.Unreachable)]
    [InlineData(401, EngineState.TokenRejected)]
    public async Task A_busy_engine_or_a_refused_token_keeps_the_request(int status, EngineState state)
    {
        await tutti.FaultAsync(new { kind = "status", status });

        var failure = await Assert.ThrowsAsync<EngineUnavailableException>(() => client.CreateJobAsync(Body, "key-3", default));

        Assert.Equal(state, failure.State);
    }

    // Traces to: L2-028
    [Fact]
    public async Task A_refused_draft_is_not_retried()
    {
        var refusal = await Assert.ThrowsAsync<EngineRefusedException>(
            () => client.CreateJobAsync("""{"kind":"custom","title":"x","prompt":"y","extra":1}""", "key-4", default));

        Assert.Equal(400, refusal.Status);
    }

    // Traces to: L2-027
    [Fact]
    public async Task Without_a_token_nothing_is_sent()
    {
        secrets.Delete(SecretNames.TuttiToken);

        var failure = await Assert.ThrowsAsync<EngineUnavailableException>(() => client.GetClientAsync(default));

        Assert.Equal(EngineState.NotConfigured, failure.State);
    }
}
