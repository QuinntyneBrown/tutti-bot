using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class GoalEditTests : HostTest
{
    // Traces to: L2-003
    [Fact]
    public async Task A_done_goal_leaves_the_prompt_and_a_moved_goal_keeps_its_place()
    {
        Guid bot;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            await AddAsync(first, bot, "First");
            await AddAsync(first, bot, "Second");
            var third = await AddAsync(first, bot, "Third");

            Assert.Equal(HttpStatusCode.OK, (await PutAsync(first, bot, third, "Third, edited", place: 1)).StatusCode);
            Assert.Equal(["Third, edited", "First", "Second"], await TitlesAsync(first, bot));
            Assert.Equal(HttpStatusCode.OK, (await PutAsync(first, bot, third, "Third, edited", "Done", place: 2)).StatusCode);
        }

        await using var host = await SignedInAsync();
        Assert.Equal(["First", "Third, edited", "Second"], await TitlesAsync(host, bot));
        await host.SendAsync(bot, "Hello");
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);
        var prompt = (await Tutti.JobsAsync())[0].GetProperty("draft").GetProperty("prompt").GetString()!;
        Assert.True(prompt.IndexOf("First", StringComparison.Ordinal) < prompt.IndexOf("Second", StringComparison.Ordinal));
        Assert.DoesNotContain("Third", prompt);
    }

    // Traces to: L2-003
    [Fact]
    public async Task An_edit_beyond_a_limit_changes_nothing()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var paused = await AddAsync(host, bot, "Paused one", "Paused");
        foreach (var number in Enumerable.Range(1, 10))
        {
            await AddAsync(host, bot, $"Goal {number}");
        }

        Assert.Equal(HttpStatusCode.BadRequest, (await PutAsync(host, bot, paused, "Paused one", "Active")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await PutAsync(host, bot, paused, new string('t', 101), "Paused")).StatusCode);

        Assert.Equal("Paused one", (await TitlesAsync(host, bot))[0]);
    }

    // Traces to: L2-003
    [Fact]
    public async Task A_goal_is_deleted_once_and_only_by_its_own_bot()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var other = await host.CreateBotAsync("Finch");
        var goal = await AddAsync(host, bot, "First");

        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.DeleteAsync($"/api/bots/{other}/goals/{goal}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await PutAsync(host, other, goal, "Taken")).StatusCode);
        Assert.Equal(["First"], await TitlesAsync(host, bot));

        Assert.Equal(HttpStatusCode.NoContent, (await host.Client.DeleteAsync($"/api/bots/{bot}/goals/{goal}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.DeleteAsync($"/api/bots/{bot}/goals/{goal}")).StatusCode);
        Assert.Empty(await TitlesAsync(host, bot));
    }

    private static async Task<Guid> AddAsync(RunningHost host, Guid bot, string title, string status = "Active")
    {
        using var response = await host.Client.PostAsJsonAsync($"/api/bots/{bot}/goals", new { title, status });
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private static Task<HttpResponseMessage> PutAsync(
        RunningHost host, Guid bot, Guid goal, string title, string status = "Active", int? place = null) =>
        host.Client.PutAsJsonAsync($"/api/bots/{bot}/goals/{goal}", new { title, status, place });

    private static async Task<string[]> TitlesAsync(RunningHost host, Guid bot) =>
        [.. (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/goals")).EnumerateArray().Select(goal => goal.GetProperty("title").GetString()!)];
}
