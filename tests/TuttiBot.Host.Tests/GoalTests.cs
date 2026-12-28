using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class GoalTests : HostTest
{
    // Traces to: L2-003
    [Fact]
    public async Task A_saved_goal_appears_in_the_next_prompt_and_a_paused_one_does_not()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var other = await host.CreateBotAsync("Finch");
        await AddAsync(host, bot, "Renew the insurance", "By 31 December,  under £430", followUpOn: "2026-12-29");
        await AddAsync(host, bot, "Clear the loft", status: "Paused");
        await AddAsync(host, bot, "Book the dentist", status: "Done");
        await AddAsync(host, other, "Goal of another bot");

        await host.SendAsync(bot, "Hello");
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);

        var prompt = (await Tutti.JobsAsync())[0].GetProperty("draft").GetProperty("prompt").GetString()!;
        Assert.Contains("Renew the insurance: By 31 December,  under £430 (follow up on 2026-12-29)", prompt);
        Assert.All(["Clear the loft", "Book the dentist", "Goal of another bot"], text => Assert.DoesNotContain(text, prompt));
    }

    // Traces to: L2-003
    [Fact]
    public async Task Goals_are_read_back_exactly_after_a_restart()
    {
        Guid bot;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            await AddAsync(first, bot, "First", "line one\nline “two”", "Paused", "2027-01-06");
            await AddAsync(first, bot, "Second");
        }

        await using var host = await SignedInAsync();
        var goals = await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/goals");

        Assert.Equal(["First", "Second"], goals.EnumerateArray().Select(goal => goal.GetProperty("title").GetString()));
        Assert.Equal(
            ("line one\nline “two”", "Paused", "2027-01-06"),
            (goals[0].GetProperty("description").GetString(), goals[0].GetProperty("status").GetString(), goals[0].GetProperty("followUpOn").GetString()));
    }

    // Traces to: L2-003
    [Fact]
    public async Task A_goal_beyond_a_limit_is_refused_with_the_limit()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        foreach (var number in Enumerable.Range(1, 10))
        {
            await AddAsync(host, bot, $"Goal {number}");
        }

        Assert.Equal("Scout already has 10 active goals. Pause or finish one before adding another.", await RefusalAsync(host, bot, "status", "Eleventh"));
        Assert.Equal("Shorten the title to 100 characters or fewer.", await RefusalAsync(host, bot, "title", new string('t', 101)));
        Assert.Equal("Enter a title.", await RefusalAsync(host, bot, "title", " "));
        Assert.Equal("Shorten the description to 500 characters or fewer.", await RefusalAsync(host, bot, "description", "Long", new string('d', 501)));
        await AddAsync(host, bot, new string('t', 100), new string('d', 500), "Paused");
        using var nobody = await PostAsync(host, Guid.NewGuid(), "Lost");
        Assert.Equal(HttpStatusCode.NotFound, nobody.StatusCode);
    }

    private static Task<HttpResponseMessage> PostAsync(
        RunningHost host, Guid bot, string title, string description = "", string status = "Active", string? followUpOn = null) =>
        host.Client.PostAsJsonAsync($"/api/bots/{bot}/goals", new { title, description, status, followUpOn });

    private static async Task AddAsync(
        RunningHost host, Guid bot, string title, string description = "", string status = "Active", string? followUpOn = null)
    {
        using var response = await PostAsync(host, bot, title, description, status, followUpOn);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static async Task<string?> RefusalAsync(RunningHost host, Guid bot, string field, string title, string description = "")
    {
        using var response = await PostAsync(host, bot, title, description);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors").GetProperty(field)[0].GetString();
    }
}
