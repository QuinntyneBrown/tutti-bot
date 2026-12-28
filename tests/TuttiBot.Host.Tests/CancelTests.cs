using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class CancelTests : HostTest
{
    // Traces to: L2-030
    [Fact]
    public async Task Cancel_calls_the_route_and_waits_for_Tutti()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.HoldAsync();
        await host.SendAsync(bot, "Think for a long time");
        var job = await JobAsync(host, "Running");

        Assert.Equal(HttpStatusCode.Accepted, await CancelAsync(host, job));

        await JobAsync(host, "Cancelled");
        // Only what Tutti reports sets the job's own status.
        Assert.Equal("Cancelled|Cancelled", Row(host));
        Assert.True((await Tutti.JobsAsync())[0].GetProperty("cancelled").GetBoolean());
        await host.TranscriptAsync(bot, messages => messages.Any(message => message.Text == "The job was cancelled, so I stopped here."));
        // It is not asked again, and what ended cannot be cancelled.
        await Task.Delay(300);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, await CancelAsync(host, job));
        Assert.Equal(HttpStatusCode.NotFound, await CancelAsync(host, Guid.NewGuid()));
    }

    // Traces to: L2-030
    [Fact]
    public async Task A_job_goes_on_when_Tutti_does_not_answer_and_can_be_cancelled_later()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.HoldAsync();
        await host.SendAsync(bot, "Think for a long time");
        var job = await JobAsync(host, "Running");
        await Tutti.StopAsync();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, await CancelAsync(host, job));
        Assert.Equal("Accepted|Running", Row(host));

        await Tutti.ResumeAsync();
        Assert.Equal(HttpStatusCode.Accepted, await CancelAsync(host, job));
        await JobAsync(host, "Cancelled");
    }

    // Traces to: L2-030
    [Fact]
    public async Task A_job_that_was_never_sent_is_cancelled_here_and_not_sent_later()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        host.App.Services.GetRequiredService<Database>().Execute(
            "INSERT INTO engine_requests (id, bot_id, purpose, body, key, state, job_status, next_try_at) "
            + "VALUES ($id, $bot, 'General', '{\"timeLimitSeconds\":60,\"localOnly\":true}', 'synthetic', 'Saved', 'Queued', $later)",
            ("$id", Guid.NewGuid()), ("$bot", bot), ("$later", host.Clock.GetUtcNow().AddMinutes(2)));
        var job = await JobAsync(host, "Queued");

        Assert.Equal(HttpStatusCode.Accepted, await CancelAsync(host, job));

        await JobAsync(host, "Cancelled");
        host.Clock.Advance(TimeSpan.FromMinutes(3));
        await Task.Delay(300);
        Assert.Equal(0, (await Tutti.JobsAsync()).GetArrayLength());
    }

    private static async Task<HttpStatusCode> CancelAsync(RunningHost host, Guid job)
    {
        using var answer = await host.Client.PostAsync($"/api/work/{job}/cancel", null);
        return answer.StatusCode;
    }

    private static async Task<Guid> JobAsync(RunningHost host, string status)
    {
        JsonElement job = default;
        await Poll.UntilAsync(async () =>
        {
            var jobs = (await host.Client.GetFromJsonAsync<JsonElement>("/api/work")).GetProperty("jobs");
            return jobs.GetArrayLength() == 1 && (job = jobs[0]).GetProperty("status").GetString() == status;
        });
        return job.GetProperty("id").GetGuid();
    }

    private static string Row(RunningHost host) => Assert.Single(
        host.App.Services.GetRequiredService<Database>().Query("SELECT state || '|' || job_status FROM engine_requests", row => row.GetString(0)));
}
