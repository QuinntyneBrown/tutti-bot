using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Settings;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class CallbackTests : HostTest
{
    private const string Result = """{"summary":"Read","output":{"summary":"It costs 99 EUR","findings":[]}}""";

    // Traces to: L2-031, L2-028
    [Fact]
    public async Task A_wrong_or_stale_signature_answers_401_and_changes_nothing()
    {
        await using var host = await SignedInAsync();
        var job = await RunningJobAsync(host);
        var now = host.Clock.GetUtcNow().ToUnixTimeSeconds();
        var body = Body(job.JobId);

        Assert.Equal(HttpStatusCode.Unauthorized, await PostAsync(job, body, now, secret: new string('a', 64)));
        Assert.Equal(HttpStatusCode.Unauthorized, await PostAsync(job, body, now - 310));
        Assert.Equal(HttpStatusCode.Unauthorized, await PostAsync(job, body, now + 310));
        Assert.Equal(HttpStatusCode.Unauthorized, await PostAsync(job, body, now, signature: $"t={now}"));
        Assert.Equal(HttpStatusCode.Unauthorized, await PostAsync(job, body, now, signature: ""));
        // Signed for another request.
        Assert.Equal(HttpStatusCode.Unauthorized, await PostAsync(job with { Url = Other(job.Url) }, body, now));

        Assert.Equal("Running", State(host));
        Assert.StartsWith("http://127.0.0.1:", job.Url);
        Assert.DoesNotContain(job.Secret, string.Join('\n', Database(host).Query("SELECT body FROM engine_requests", row => row.GetString(0))));
    }

    // Traces to: L2-031, L2-006
    [Fact]
    public async Task A_valid_callback_is_saved_and_wakes_the_bot_once_also_when_repeated_after_a_restart()
    {
        var delivery = Guid.NewGuid();
        Job job;
        await using (var first = await SignedInAsync())
        {
            job = await RunningJobAsync(first);
            var now = first.Clock.GetUtcNow().ToUnixTimeSeconds();
            // Tutti itself still says Running, so only the callback can have ended it.
            Assert.Equal(HttpStatusCode.OK, await PostAsync(job, Body(job.JobId), now, delivery));
            Assert.Equal("Done", State(first));
            Assert.Equal(HttpStatusCode.OK, await PostAsync(job, Body(job.JobId), now, delivery));
            await Poll.UntilAsync(() => Events(first) == 1);
        }

        await using var second = await SignedInAsync();
        await Tutti.ReleaseAsync();
        var there = job with { Url = second.Url + new Uri(job.Url).AbsolutePath[1..] };
        Assert.Equal(HttpStatusCode.OK, await PostAsync(there, Body(job.JobId), second.Clock.GetUtcNow().ToUnixTimeSeconds(), delivery));
        await Task.Delay(300);

        Assert.Equal(1, Events(second));
        Assert.Equal(1, Database(second).Query("SELECT count(*) FROM research_results", row => row.GetInt32(0)).Single());
    }

    // Traces to: L2-031
    [Fact]
    public async Task A_signed_callback_for_another_job_creates_nothing()
    {
        await using var host = await SignedInAsync();
        var job = await RunningJobAsync(host);
        var now = host.Clock.GetUtcNow().ToUnixTimeSeconds();

        Assert.Equal(HttpStatusCode.OK, await PostAsync(job, Body(Guid.NewGuid()), now));

        Assert.Equal("Running", State(host));
        Assert.Equal(0, Events(host));
        Assert.Equal(2, Database(host).Query("SELECT count(*) FROM engine_requests", row => row.GetInt32(0)).Single());
    }

    // Traces to: L2-031
    [Fact]
    public async Task Tuttis_own_callback_ends_the_job_without_a_poll()
    {
        // With a minute between polls, only the callbacks can be this fast.
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMinutes(1) };
        await using var host = await RunningHost.StartAsync(Folder.Path, Tutti, settings: settings);
        await host.SignInAsync();
        var bot = await host.CreateBotAsync();

        await host.SendAsync(bot, "Hello");

        Assert.Equal("Scripted reply to: Hello", (await host.TranscriptAsync(bot, messages => messages.Count == 2))[1].Text);
    }

    private static string Body(Guid jobId) =>
        $$"""{"type":"job.succeeded","jobId":"{{jobId}}","status":"Succeeded","result":{{Result}},"occurredAt":"2026-12-28T10:00:00Z"}""";

    private static string Other(string url) => url[..^32] + Guid.NewGuid().ToString("N");

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private static string State(RunningHost host) => Database(host)
        .Query("SELECT state FROM actions WHERE kind = 'research.run'", row => row.GetString(0)).Single();

    private static int Events(RunningHost host) => Database(host)
        .Query("SELECT count(*) FROM wake_ups WHERE origin = 'Event'", row => row.GetInt32(0)).Single();

    private static async Task<HttpStatusCode> PostAsync(
        Job job, string body, long at, Guid? delivery = null, string? secret = null, string? signature = null)
    {
        var signed = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret ?? job.Secret), Encoding.UTF8.GetBytes($"{at}.{body}"));
        using var client = new HttpClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, job.Url);
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        request.Headers.Add("Tutti-Delivery", (delivery ?? Guid.NewGuid()).ToString());
        request.Headers.TryAddWithoutValidation("Tutti-Signature", signature ?? $"t={at},v1={Convert.ToHexStringLower(signed)}");
        using var response = await client.SendAsync(request);
        return response.StatusCode;
    }

    /// <summary>A research job that Tutti runs until <c>ReleaseAsync</c>.</summary>
    private async Task<Job> RunningJobAsync(RunningHost host)
    {
        host.App.Services.GetRequiredService<ISettingStore>().Set(SettingKeys.ContainmentCheck, "{}");
        var bot = await host.CreateBotAsync();
        await Tutti.ScriptAsync(new { output = new { actions = new[]
        {
            new { kind = "research.run", values = new { question = "What does it cost?" }, reason = "Test" },
        }, more = false } });
        await Tutti.HoldAsync();
        await host.SendAsync(bot, "Find a price");
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);
        var think = (await Tutti.JobsAsync())[0];
        var thinkCallback = think.GetProperty("draft").GetProperty("callback");
        // Only the thinking job ends: its callback comes from the test.
        await PostAsync(
            new(think.GetProperty("id").GetGuid(), thinkCallback.GetProperty("url").GetString()!, thinkCallback.GetProperty("secret").GetString()!),
            $$"""
            {"type":"job.succeeded","jobId":"{{think.GetProperty("id").GetGuid()}}","status":"Succeeded","result":{"output":{"actions":[
            {"kind":"research.run","values":{"question":"What does it cost?"},"reason":"Test"}],"more":false} } }
            """,
            host.Clock.GetUtcNow().ToUnixTimeSeconds());
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 2);
        await Poll.UntilAsync(() => Database(host).Query("SELECT 1 FROM engine_requests WHERE job_status = 'Running' AND action_id IS NOT NULL", row => row.GetInt32(0)).Count == 1);
        var job = (await Tutti.JobsAsync())[1];
        var callback = job.GetProperty("draft").GetProperty("callback");
        return new(job.GetProperty("id").GetGuid(), callback.GetProperty("url").GetString()!, callback.GetProperty("secret").GetString()!);
    }

    private sealed record Job(Guid JobId, string Url, string Secret);
}
