using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ActionLogTests : HostTest
{
    private static readonly string[] Changing = ["POST", "PUT", "PATCH", "DELETE"];

    private readonly List<BotAction> executed = [];

    // Traces to: L2-040
    [Fact]
    public async Task Each_end_state_is_logged_with_decision_and_channel()
    {
        List<string> written;
        await using (var host = await StartAsync())
        {
            var bot = await host.CreateBotAsync();
            await Tutti.ScriptAsync(new { output = new { actions = new[]
            {
                Proposal("message.owner", "Hello"),
                Proposal(RecordingAction.Unlisted, "Yes"),
                Proposal(RecordingAction.Unlisted, "No"),
                Proposal(RecordingAction.Unlisted, "Late"),
                Proposal("calendar.book", "Unknown"),
            }, more = false } });
            await host.SendAsync(bot, "Do all of it");
            await Poll.UntilAsync(async () => (await RequestsAsync(host)).Count == 3);

            var requests = await RequestsAsync(host);
            await AnswerAsync(host, requests["Yes"], "approve");
            await AnswerAsync(host, requests["No"], "decline");
            Database(host).Execute(
                "UPDATE approvals SET expires_at = $past WHERE id = $id",
                ("$past", host.Clock.GetUtcNow().AddMinutes(-1)), ("$id", requests["Late"].GetProperty("id").GetGuid()));
            host.Clock.Advance(TimeSpan.FromSeconds(61));
            await Poll.UntilAsync(() => Log(host).Total == 5);

            var entries = Log(host).Items;
            written = [.. entries.Select(Line)];
            Assert.Equal(
                [
                    "Done message.owner Hello Run   ",
                    "Done test.send Yes Ask Approved Ui ",
                    "Declined test.send No Ask Declined Ui ",
                    "Expired test.send Late Ask Expired  ",
                    "Rejected calendar.book Unknown    The kind is not registered",
                ],
                written.Order(Comparer<string>.Create((one, other) => Place(one) - Place(other))));
            Assert.All(entries, entry =>
            {
                Assert.Equal((bot, "Scout", "Because"), (entry.BotId, entry.Bot, entry.Reason));
                Assert.InRange(entry.EndedAt, entry.ProposedAt!.Value, host.Clock.GetUtcNow());
                Assert.Equal(entry.Decision is null, entry.DecidedAt is null);
                Assert.Equal(entry, Reader(host).Find(entry.Id));
            });
        }

        // A restart runs nothing again and writes nothing again.
        await using var second = await StartAsync();
        await Task.Delay(300);
        Assert.Equal(written, Log(second).Items.Select(Line));
    }

    // Traces to: L2-040
    [Fact]
    public async Task Entries_can_be_narrowed_and_come_50_at_a_time_the_last_first()
    {
        await using var host = await StartAsync();
        var (scout, finch) = (await host.CreateBotAsync(), await host.CreateBotAsync("Finch"));
        for (var number = 1; number <= 51; number++)
        {
            Write(host, scout, "email.send", "Done", number);
        }

        Write(host, finch, "email.send", "Declined", 60);
        Write(host, finch, "goal.change", "Done", 61);

        var (first, second, past) = (Log(host), Log(host, page: 2), Log(host, page: 9));
        Assert.Equal((50, 53, "goal.change"), (first.Items.Count, first.Total, first.Items[0].Kind));
        Assert.Equal((3, 2), (second.Items.Count, second.Page));
        Assert.Equal((3, 2), (past.Items.Count, past.Page));
        Assert.Equal(51, Log(host, new(scout)).Total);
        Assert.Equal(52, Log(host, new(Kind: "email.send")).Total);
        Assert.Equal(1, Log(host, new(finch, "email.send", "Declined")).Total);
        Assert.Equal((0, 1), (Log(host, new(scout, "goal.change")).Total, Log(host, new(scout, "goal.change")).Page));
    }

    // Traces to: L2-040
    [Fact]
    public async Task No_route_changes_or_deletes_an_entry()
    {
        await using var host = await StartAsync();

        var changing = host.App.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(route => route.RoutePattern.RawText!.Split('/').Contains("log", StringComparer.OrdinalIgnoreCase))
            .SelectMany(route => route.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? Changing)
            .Intersect(Changing);

        Assert.Empty(changing);
    }

    private static object Proposal(string kind, string text) => new { kind, values = new { text }, reason = "Because" };

    private static string Line(ActionLogEntry entry) => string.Join(
        ' ', entry.Outcome, entry.Kind, JsonDocument.Parse(entry.Content!).RootElement.GetProperty("text"), entry.Policy, entry.Decision, entry.Channel,
        entry.Detail);

    private static int Place(string line) => Array.FindIndex(["Hello", "Yes", "No", "Late", "Unknown"], line.Contains);

    private static async Task<Dictionary<string, JsonElement>> RequestsAsync(RunningHost host) =>
        (await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).EnumerateArray()
            .Where(request => request.GetProperty("state").GetString() == "Pending")
            .ToDictionary(request => request.GetProperty("values").GetProperty("text").GetString()!);

    private static async Task AnswerAsync(RunningHost host, JsonElement request, string answer)
    {
        using var response = await host.Client.PostAsJsonAsync(
            $"/api/approvals/{request.GetProperty("id").GetGuid()}/{answer}", new { digest = request.GetProperty("digest").GetString() });
        response.EnsureSuccessStatusCode();
    }

    private static void Write(RunningHost host, Guid bot, string kind, string outcome, int minute) => Database(host).Execute(
        "INSERT INTO action_log (bot_id, at, kind, content, reason, outcome) VALUES ($bot, $at, $kind, '{}', 'Because', $outcome)",
        ("$bot", bot), ("$at", host.Clock.GetUtcNow().AddMinutes(minute)), ("$kind", kind), ("$outcome", outcome));

    private static IActionLogReader Reader(RunningHost host) => host.App.Services.GetRequiredService<IActionLogReader>();

    private static ActionLogPage Log(RunningHost host, ActionLogFilter? filter = null, int page = 1) => Reader(host).Page(filter ?? new(), page);

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private async Task<RunningHost> StartAsync()
    {
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(settings, Tutti.Url, Tutti.Token, replace: services =>
            services.AddRecordingAction(RecordingAction.Unlisted, executed));
        await host.SignInAsync();
        return host;
    }
}
