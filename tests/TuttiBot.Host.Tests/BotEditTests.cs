using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

/// <summary>Only the owner's own edit changes what a bot is told to do.</summary>
public sealed class BotEditTests : HostTest
{
    // Traces to: L2-001, L2-002
    [Fact]
    public async Task The_next_wake_up_uses_the_new_instructions_and_a_duplicate_name_is_refused()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await host.CreateBotAsync("Finch", "Keep synthetic photos");
        var agents = "# How to work\n" + new string('a', 7986);

        using var saved = await SaveAsync(host, bot, "Atlas", "Keep synthetic papers", agents);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var refused = await RefusalsAsync(await SaveAsync(host, bot, "FINCH", "Keep synthetic papers", agents));

        Assert.Equal("A bot is already called Finch. Choose another name.", refused["name"]);
        await host.SendAsync(bot, "Hello");
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);
        var prompt = await PromptAsync(0);
        Assert.All(["Atlas", "Keep synthetic papers", agents], text => Assert.Contains(text, prompt));
        Assert.DoesNotContain("Watch synthetic prices", prompt);
    }

    // Traces to: L2-002
    [Fact]
    public async Task A_prompt_holds_nothing_of_another_bots_instructions()
    {
        await using var host = await SignedInAsync();
        var scout = await host.CreateBotAsync("Scout", "purpose-of-scout");
        var finch = await host.CreateBotAsync("Finch", "purpose-of-finch");
        await SaveAsync(host, scout, "Scout", "purpose-of-scout", "agents-of-scout");
        await SaveAsync(host, finch, "Finch", "purpose-of-finch", "agents-of-finch");

        await host.SendAsync(scout, "Hello");
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);

        var prompt = await PromptAsync(0);
        Assert.Contains("agents-of-scout", prompt);
        Assert.DoesNotContain("of-finch", prompt);
    }

    // Traces to: L2-001, L2-002
    [Fact]
    public async Task Every_refused_field_states_its_fix_and_nothing_is_saved()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();

        var refused = await RefusalsAsync(await SaveAsync(host, bot, " ", new string('p', 2001), new string('a', 8001)));

        Assert.Equal("Enter a name.", refused["name"]);
        Assert.Equal("Say what this bot is for, in 1 to 2,000 characters.", refused["purpose"]);
        Assert.Equal("Shorten the agents file to 8,000 characters or fewer.", refused["agentsFile"]);
        Assert.Equal("Scout", (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}")).GetProperty("name").GetString());
        using var nobody = await SaveAsync(host, Guid.NewGuid(), "Atlas", "Keep synthetic papers", "");
        Assert.Equal(HttpStatusCode.NotFound, nobody.StatusCode);
    }

    private static Task<HttpResponseMessage> SaveAsync(RunningHost host, Guid bot, string name, string purpose, string agentsFile) =>
        host.Client.PutAsJsonAsync($"/api/bots/{bot}", new { name, purpose, agentsFile });

    private static async Task<Dictionary<string, string>> RefusalsAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors").EnumerateObject()
            .ToDictionary(field => field.Name, field => field.Value[0].GetString()!);
    }

    private async Task<string> PromptAsync(int job) =>
        (await Tutti.JobsAsync())[job].GetProperty("draft").GetProperty("prompt").GetString()!;
}
