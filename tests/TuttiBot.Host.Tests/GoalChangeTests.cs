using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class GoalChangeTests : HostTest
{
    // Traces to: L2-003
    [Fact]
    public async Task A_goal_change_waits_until_approved()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var request = await AskAsync(host, bot, await AddGoalAsync(host, bot), new { status = "Done", followUpOn = (string?)null });

        var waiting = await GoalAsync(host, bot);
        Assert.Equal("Active", waiting.GetProperty("status").GetString());
        Assert.Equal(request.GetProperty("id").GetGuid(), waiting.GetProperty("changeWaiting").GetGuid());
        Assert.Equal("Renew the insurance", request.GetProperty("current").GetProperty("title").GetString());

        (await AnswerAsync(host, request, "approve")).EnsureSuccessStatusCode();

        var changed = await GoalAsync(host, bot);
        Assert.Equal(
            ("Renew the insurance", "By 31 December", "Done"),
            (changed.GetProperty("title").GetString(), changed.GetProperty("description").GetString(), changed.GetProperty("status").GetString()));
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("followUpOn").ValueKind);
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("changeWaiting").ValueKind);
        Assert.Equal(["Done"], Rows(host, "SELECT state FROM actions"));
    }

    // Traces to: L2-003
    [Fact]
    public async Task A_declined_change_leaves_the_goal()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var request = await AskAsync(host, bot, await AddGoalAsync(host, bot), new { title = "Something else" });

        (await AnswerAsync(host, request, "decline")).EnsureSuccessStatusCode();

        Assert.Equal("Renew the insurance", (await GoalAsync(host, bot)).GetProperty("title").GetString());
    }

    // Traces to: L2-003, L2-036
    [Fact]
    public async Task An_approval_of_a_goal_edited_meanwhile_changes_nothing()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var goal = await AddGoalAsync(host, bot);
        var request = await AskAsync(host, bot, goal, new { title = "The bot's title" });
        await host.Client.PutAsJsonAsync($"/api/bots/{bot}/goals/{goal}", new { title = "The owner's title", status = "Active" });

        using var stale = await AnswerAsync(host, request, "approve");

        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        Assert.Equal("The owner's title", (await GoalAsync(host, bot)).GetProperty("title").GetString());
        var fresh = (await stale.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("request");
        Assert.Equal("The owner's title", fresh.GetProperty("current").GetProperty("title").GetString());
        (await AnswerAsync(host, fresh, "approve")).EnsureSuccessStatusCode();
        Assert.Equal("The bot's title", (await GoalAsync(host, bot)).GetProperty("title").GetString());
    }

    // Traces to: L2-003
    [Fact]
    public async Task An_approved_change_that_no_longer_fits_fails_and_says_so()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var request = await AskAsync(host, bot, await AddGoalAsync(host, bot, "Paused"), new { status = "Active" });
        foreach (var _ in Enumerable.Range(0, 10))
        {
            await AddGoalAsync(host, bot);
        }

        await AnswerAsync(host, request, "approve");

        Assert.Equal("Paused", (await GoalAsync(host, bot)).GetProperty("status").GetString());
        Assert.Equal(["Failed"], Rows(host, "SELECT state FROM actions"));
        Assert.Contains(Rows(host, "SELECT text FROM messages"), text => text.Contains("was not changed", StringComparison.Ordinal));
    }

    // Traces to: L2-003, L2-033
    [Theory]
    [InlineData("""{"goalId":"$goal"}""")]
    [InlineData("""{"goalId":"$goal","status":"Finished"}""")]
    [InlineData("""{"goalId":"$goal","status":"1"}""")]
    [InlineData("""{"goalId":"$goal","followUpOn":"soon"}""")]
    [InlineData("""{"goalId":"$goal","title":" "}""")]
    [InlineData("""{"goalId":"5f0a4b52-9d8c-4d3f-8a53-0e6f1f6f2f11","title":"Not mine"}""")]
    public async Task A_change_that_does_not_fit_is_rejected(string values)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var goal = await AddGoalAsync(host, bot);

        await ProposeAsync(host, bot, JsonSerializer.Deserialize<JsonElement>(values.Replace("$goal", $"{goal}", StringComparison.Ordinal)));

        await Poll.UntilAsync(() => Rows(host, "SELECT kind FROM action_log WHERE outcome = 'Rejected'") is ["goal.change"]);
        Assert.Empty(Rows(host, "SELECT id FROM approvals"));
    }

    private async Task<JsonElement> AskAsync(RunningHost host, Guid bot, Guid goal, object change)
    {
        var values = JsonSerializer.SerializeToNode(change)!;
        values["goalId"] = goal;
        await ProposeAsync(host, bot, values);
        JsonElement pending = default;
        await Poll.UntilAsync(async () =>
            (pending = await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).GetArrayLength() == 1);
        return pending[0];
    }

    private async Task ProposeAsync(RunningHost host, Guid bot, object values)
    {
        await Tutti.ScriptAsync(new
        {
            output = new { actions = new[] { new { kind = "goal.change", values, reason = "Test" } }, more = false },
        });
        await host.SendAsync(bot, "Change it");
    }

    private static Task<HttpResponseMessage> AnswerAsync(RunningHost host, JsonElement request, string answer) =>
        host.Client.PostAsJsonAsync(
            $"/api/approvals/{request.GetProperty("id").GetString()}/{answer}", new { digest = request.GetProperty("digest").GetString() });

    private static async Task<Guid> AddGoalAsync(RunningHost host, Guid bot, string status = "Active")
    {
        using var response = await host.Client.PostAsJsonAsync(
            $"/api/bots/{bot}/goals",
            new { title = "Renew the insurance", description = "By 31 December", status, followUpOn = "2026-12-15" });
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private static async Task<JsonElement> GoalAsync(RunningHost host, Guid bot) =>
        (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/goals"))[0];

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
