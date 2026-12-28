using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Domain.Actions;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ExpiryTests : HostTest
{
    private readonly List<BotAction> executed = [];

    // Traces to: L2-037, L2-036
    [Fact]
    [FailureRow("Host restarts")]
    public async Task A_request_that_expired_while_stopped_is_expired_before_any_approval()
    {
        JsonElement request;
        await using (var first = await StartAsync())
        {
            request = await AskAsync(first);
            first.App.Services.GetRequiredService<Database>().Execute("UPDATE approvals SET expires_at = '2020-01-01T00:00:00.0000000+00:00'");
        }

        await using var second = await StartAsync(signIn: false);
        // Nobody has asked for anything yet.
        Assert.Equal("Expired|Expired", State(second));

        await second.SignInAsync();
        await AssertTooLateAsync(second, request);
    }

    // Traces to: L2-037
    [Fact]
    public async Task A_request_expires_after_24_hours_and_not_before()
    {
        await using var host = await StartAsync();
        var request = await AskAsync(host);
        host.Clock.Advance(TimeSpan.FromHours(8));
        await host.Client.GetAsync("/api/bots");
        host.Clock.Advance(TimeSpan.FromHours(8));
        await host.Client.GetAsync("/api/bots");
        host.Clock.Advance(TimeSpan.FromHours(7));
        await Task.Delay(300);
        Assert.Equal("Waiting|Pending", State(host));

        host.Clock.Advance(TimeSpan.FromHours(1.1));

        await Poll.UntilAsync(() => State(host) == "Expired|Expired");
        await AssertTooLateAsync(host, request);
    }

    private async Task AssertTooLateAsync(RunningHost host, JsonElement request)
    {
        foreach (var answer in new[] { "approve", "decline" })
        {
            using var late = await host.Client.PostAsJsonAsync(
                $"/api/approvals/{request.GetProperty("id").GetGuid()}/{answer}", new { digest = request.GetProperty("digest").GetString() });
            Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
            var told = await late.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("This request expired, so nothing was done.", told.GetProperty("detail").GetString());
        }

        Assert.Empty(executed);
        Assert.Equal("Expired|Expired", State(host));
    }

    private async Task<RunningHost> StartAsync(bool signIn = true)
    {
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(settings, Tutti.Url, Tutti.Token, replace: services =>
            services.AddRecordingAction(RecordingAction.Unlisted, executed));
        if (signIn)
        {
            await host.SignInAsync();
        }

        return host;
    }

    private async Task<JsonElement> AskAsync(RunningHost host)
    {
        await Tutti.ScriptAsync(new { output = new { actions = new object[]
        {
            new { kind = RecordingAction.Unlisted, values = new { to = "a" }, reason = "Test" },
        }, more = false } });
        await host.SendAsync(await host.CreateBotAsync(), "Do it");
        JsonElement pending = default;
        await Poll.UntilAsync(async () =>
            (pending = await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).GetArrayLength() == 1);
        return pending[0];
    }

    private static string State(RunningHost host) => host.App.Services.GetRequiredService<Database>()
        .Query("SELECT a.state || '|' || p.state FROM actions a JOIN approvals p ON p.action_id = a.id", row => row.GetString(0)).Single();
}
