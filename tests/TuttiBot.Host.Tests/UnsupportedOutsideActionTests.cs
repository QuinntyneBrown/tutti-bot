using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class UnsupportedOutsideActionTests : HostTest
{
    // Traces to: L2-039
    [Fact]
    public async Task Money_spend_asks_and_fails_cleanly_when_approved_without_spending()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var approval = await ProposeAsync(host, bot, "money.spend", new { amount = 25.50, currency = "USD", merchant = "Example Shop", description = "Synthetic purchase" });

        Assert.Equal("money.spend", approval.GetProperty("kind").GetString());
        await ApproveAsync(host, approval);

        await Poll.UntilAsync(() => State(host, "money.spend") == "Failed");
        await Poll.UntilAsync(() => HostMessages(host).Any(m => m.Contains("nothing can carry it out", StringComparison.OrdinalIgnoreCase)));
        Assert.Equal("Failed", Outcome(host, "money.spend"));
    }

    // Traces to: L2-039
    [Fact]
    public async Task Account_signup_asks_and_fails_cleanly_when_approved_without_signing_up()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var approval = await ProposeAsync(host, bot, "account.signup", new { site = "https://service.example", email = "owner@example.com", purpose = "Synthetic account" });

        Assert.Equal("account.signup", approval.GetProperty("kind").GetString());
        await ApproveAsync(host, approval);

        await Poll.UntilAsync(() => State(host, "account.signup") == "Failed");
        await Poll.UntilAsync(() => HostMessages(host).Any(m => m.Contains("nothing can carry it out", StringComparison.OrdinalIgnoreCase)));
        Assert.Equal("Failed", Outcome(host, "account.signup"));
    }

    private async Task<JsonElement> ProposeAsync(RunningHost host, Guid bot, string kind, object values)
    {
        await Tutti.ScriptAsync(new { output = new { actions = new[] { new { kind, values, reason = "Test" } }, more = false } });
        await host.SendAsync(bot, $"Please try {kind}");
        JsonElement pending = default;
        await Poll.UntilAsync(async () =>
            (pending = await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).GetArrayLength() == 1);
        return pending[0];
    }

    private static async Task ApproveAsync(RunningHost host, JsonElement request) => (await host.Client.PostAsJsonAsync(
        $"/api/approvals/{request.GetProperty("id").GetGuid()}/approve",
        new { digest = request.GetProperty("digest").GetString() })).EnsureSuccessStatusCode();

    private static string State(RunningHost host, string kind) =>
        Rows(host, $"SELECT state FROM actions WHERE kind = '{kind}' ORDER BY rowid DESC LIMIT 1").Single();

    private static string Outcome(RunningHost host, string kind) =>
        Rows(host, $"SELECT outcome FROM action_log WHERE kind = '{kind}' ORDER BY rowid DESC LIMIT 1").Single();

    private static List<string> HostMessages(RunningHost host) =>
        Rows(host, "SELECT text FROM messages WHERE sender = 'Host'");

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
