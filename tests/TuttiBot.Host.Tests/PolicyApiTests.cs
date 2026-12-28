using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class PolicyApiTests : HostTest
{
    // Traces to: L2-034
    [Fact]
    public async Task An_override_changes_only_that_bot()
    {
        object answer = new { output = new { actions = new object[]
        {
            new { kind = "message.owner", values = new { text = "Sent" }, reason = "Test" },
        }, more = false } };
        await Tutti.ScriptAsync(answer, answer);
        await using var host = await SignedInAsync();
        var (asking, running) = (await host.CreateBotAsync("A"), await host.CreateBotAsync("B"));

        Assert.Equal(HttpStatusCode.OK, await SaveAsync(host, $"bots/{asking}/policy", "message.owner", "Ask"));

        Assert.Equal("Ask over Run", await RuleAsync(host, $"bots/{asking}/policy", "message.owner"));
        Assert.Equal(" over Run", await RuleAsync(host, $"bots/{running}/policy", "message.owner"));
        Assert.Equal(" over Run", await RuleAsync(host, "policy", "message.owner"));
        await host.SendAsync(asking, "Hi");
        await StatesAsync(host, asking, "Waiting");
        await host.SendAsync(running, "Hi");
        await StatesAsync(host, running, "Done");
    }

    // Traces to: L2-034
    [Fact]
    public async Task A_default_applies_to_every_bot_until_a_bot_has_its_own_and_an_override_can_be_taken_back()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        Assert.Equal(HttpStatusCode.OK, await SaveAsync(host, $"bots/{bot}/policy", "goal.change", "Run"));
        Assert.Equal(HttpStatusCode.OK, await SaveAsync(host, "policy", "research.run", "Ask"));

        Assert.Equal(" over Ask", await RuleAsync(host, $"bots/{bot}/policy", "research.run"));
        Assert.Equal("Run over Ask", await RuleAsync(host, $"bots/{bot}/policy", "goal.change"));

        Assert.Equal(HttpStatusCode.OK, await SaveAsync(host, $"bots/{bot}/policy", "goal.change", null));
        Assert.Equal(" over Ask", await RuleAsync(host, $"bots/{bot}/policy", "goal.change"));
    }

    // Traces to: L2-034
    [Theory]
    [InlineData("policy.set", "Run")]
    [InlineData("message.owner", "Always")]
    [InlineData("message.owner", null)]
    public async Task An_unknown_kind_or_value_is_refused_and_nothing_is_saved(string kind, string? decision)
    {
        await using var host = await SignedInAsync();
        await host.CreateBotAsync();

        var status = await SaveAsync(host, "policy", kind, decision, ("research.run", "Ask"));

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal(" over Run", await RuleAsync(host, "policy", "research.run"));
        Assert.Equal(HttpStatusCode.NotFound, await SaveAsync(host, $"bots/{Guid.NewGuid()}/policy", "message.owner", "Ask"));
    }

    private static async Task<HttpStatusCode> SaveAsync(
        RunningHost host, string route, string kind, string? decision, params (string Kind, string Decision)[] others)
    {
        var decisions = others.ToDictionary(other => other.Kind, other => (string?)other.Decision);
        decisions[kind] = decision;
        using var response = await host.Client.PutAsJsonAsync($"/api/{route}", new { decisions });
        return response.StatusCode;
    }

    /// <summary>The bot's own decision and the one for every bot.</summary>
    private static async Task<string> RuleAsync(RunningHost host, string route, string kind)
    {
        var rule = (await host.Client.GetFromJsonAsync<JsonElement>($"/api/{route}")).EnumerateArray()
            .Single(rule => rule.GetProperty("kind").GetString() == kind);
        return $"{rule.GetProperty("own")} over {rule.GetProperty("default")}";
    }

    private static Task StatesAsync(RunningHost host, Guid bot, string states)
    {
        var database = host.App.Services.GetRequiredService<Database>();
        return Poll.UntilAsync(() => string.Join(
            ',', database.Query("SELECT state FROM actions WHERE bot_id = $bot", row => row.GetString(0), ("$bot", bot))) == states);
    }
}
