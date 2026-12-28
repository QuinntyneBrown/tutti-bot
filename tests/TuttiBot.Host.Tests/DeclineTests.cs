using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Domain.Actions;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class DeclineTests : HostTest
{
    private readonly List<BotAction> executed = [];

    // Traces to: L2-035, L2-036
    [Fact]
    public async Task A_declined_request_cannot_be_approved()
    {
        JsonElement request;
        await using (var first = await StartAsync())
        {
            request = await AskAsync(first);

            using var declined = await AnswerAsync(first, request, "decline");
            declined.EnsureSuccessStatusCode();
            Assert.Equal("Declined", State(first));
            Assert.Equal(HttpStatusCode.OK, (await AnswerAsync(first, request, "decline")).StatusCode);

            // A tab that still shows the request.
            using var stale = await AnswerAsync(first, request, "approve");
            Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        }

        await using var second = await StartAsync();
        Assert.Equal("Declined", State(second));
        Assert.Equal(HttpStatusCode.Conflict, (await AnswerAsync(second, request, "approve")).StatusCode);
        Assert.Empty(executed);
    }

    // Traces to: L2-035, L2-036
    [Fact]
    public async Task An_approved_request_can_no_longer_be_declined()
    {
        await using var host = await StartAsync();
        var request = await AskAsync(host);
        (await AnswerAsync(host, request, "approve")).EnsureSuccessStatusCode();

        using var late = await AnswerAsync(host, request, "decline");

        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
        Assert.Equal("Done", State(host));
    }

    private async Task<RunningHost> StartAsync()
    {
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(settings, Tutti.Url, Tutti.Token, replace: services =>
            services.AddRecordingAction(RecordingAction.Unlisted, executed));
        await host.SignInAsync();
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

    private static Task<HttpResponseMessage> AnswerAsync(RunningHost host, JsonElement request, string answer) =>
        host.Client.PostAsJsonAsync(
            $"/api/approvals/{request.GetProperty("id").GetGuid()}/{answer}", new { digest = request.GetProperty("digest").GetString() });

    private static string State(RunningHost host) => host.App.Services.GetRequiredService<Database>()
        .Query("SELECT state FROM actions", row => row.GetString(0)).Single();
}
