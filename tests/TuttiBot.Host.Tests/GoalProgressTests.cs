using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class GoalProgressTests : HostTest
{
    // Traces to: L2-003
    [Fact]
    public async Task A_progress_proposal_adds_a_note_without_asking()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var goal = await AddGoalAsync(host, bot);
        await Tutti.ScriptAsync(Progress(goal, "The synthetic price fell to 398"));

        await host.SendAsync(bot, "Any news?");
        await Poll.UntilAsync(async () => (await GoalAsync(host, bot)).GetProperty("lastNote").ValueKind == JsonValueKind.Object);

        var noted = await GoalAsync(host, bot);
        Assert.Equal("The synthetic price fell to 398", noted.GetProperty("lastNote").GetProperty("text").GetString());
        Assert.Equal(host.Clock.GetUtcNow(), noted.GetProperty("lastNote").GetProperty("at").GetDateTimeOffset(), TimeSpan.FromMinutes(1));
        Assert.Equal(
            ("Renew the insurance", "By 31 December", "Active"),
            (noted.GetProperty("title").GetString(), noted.GetProperty("description").GetString(), noted.GetProperty("status").GetString()));
        Assert.Equal(["goal.progress|Done"], Rows(host, "SELECT kind || '|' || state FROM actions"));

        await host.SendAsync(bot, "And now?");
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 2);
        Assert.Contains("fell to 398", (await Tutti.JobsAsync())[1].GetProperty("draft").GetProperty("prompt").GetString());
    }

    // Traces to: L2-003
    [Fact]
    public async Task A_note_for_another_bots_goal_is_rejected_and_logged()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var other = await host.CreateBotAsync("Finch");
        var goal = await AddGoalAsync(host, other);
        await Tutti.ScriptAsync(Progress(goal, "Not mine"));

        await host.SendAsync(bot, "Any news?");
        await Poll.UntilAsync(() => Rows(host, "SELECT kind FROM action_log WHERE outcome = 'Rejected'").Count == 1);

        Assert.Equal(["goal.progress"], Rows(host, "SELECT kind FROM action_log WHERE outcome = 'Rejected'"));
        Assert.Empty(Rows(host, "SELECT text FROM goal_notes"));
    }

    // Traces to: L2-003, L2-010
    [Fact]
    public async Task A_stop_while_it_runs_leaves_one_note()
    {
        Guid bot;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            await Tutti.ScriptAsync(Progress(await AddGoalAsync(first, bot), "Once"));
            await first.SendAsync(bot, "Any news?");
            await Poll.UntilAsync(() => Rows(first, "SELECT text FROM goal_notes").Count == 1);
            // As if the host had stopped before it could mark the wake-up as handled.
            first.App.Services.GetRequiredService<Database>().Execute("UPDATE actions SET state = 'Running'");
            first.App.Services.GetRequiredService<Database>().Execute("UPDATE wake_ups SET state = 'Handling'");
        }

        await using var host = await SignedInAsync();
        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM actions") is ["Done"]);

        Assert.Equal(["Once"], Rows(host, "SELECT text FROM goal_notes"));
    }

    private static object Progress(Guid goalId, string note) => new
    {
        output = new { actions = new[] { new { kind = "goal.progress", values = new { goalId, note }, reason = "Test" } }, more = false },
    };

    private static async Task<Guid> AddGoalAsync(RunningHost host, Guid bot)
    {
        using var response = await host.Client.PostAsJsonAsync(
            $"/api/bots/{bot}/goals", new { title = "Renew the insurance", description = "By 31 December", status = "Active" });
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private static async Task<JsonElement> GoalAsync(RunningHost host, Guid bot) =>
        (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/goals"))[0];

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
