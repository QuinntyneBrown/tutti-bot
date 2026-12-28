using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class SendAgainTests : HostTest
{
    // Traces to: L2-038
    [Fact]
    public async Task Trying_again_makes_a_new_action_that_waits()
    {
        await using var smtp = await FakeSmtpProcess.StartAsync(silent: true);
        await using var host = await MailHost.StartAsync(Folder.Path, Tutti, smtp);
        var first = await SendUnclearAsync(host, smtp, asks: true);

        var answers = await Task.WhenAll(Enumerable.Range(0, 3).Select(_ => RetryAsync(host, first)));

        var request = Assert.Single(answers.DistinctBy(answer => answer.GetProperty("id").GetGuid()));
        Assert.Equal("Pending", request.GetProperty("state").GetString());
        Assert.NotEqual(first.GetProperty("actionId").GetGuid(), request.GetProperty("actionId").GetGuid());
        Assert.Equal(first.GetProperty("values").GetRawText(), request.GetProperty("values").GetRawText());
        Assert.Equal(["Failed", "Waiting"], States(host));
        var shown = Assert.Single(await ApprovalsAsync(host));
        Assert.Equal(request.GetProperty("id").GetGuid(), shown.GetProperty("id").GetGuid());
        await Task.Delay(300);
        Assert.Single(await smtp.MessagesAsync());

        await ApproveAsync(host, request);
        await Poll.UntilAsync(async () => (await smtp.MessagesAsync()).Count == 2);
    }

    // Traces to: L2-038
    [Fact]
    public async Task An_email_the_policy_lets_run_needs_an_approval_the_second_time()
    {
        await using var smtp = await FakeSmtpProcess.StartAsync(silent: true);
        await using var host = await MailHost.StartAsync(Folder.Path, Tutti, smtp);
        var first = await SendUnclearAsync(host, smtp, asks: false);

        await RetryAsync(host, first);

        Assert.Equal(["Failed", "Waiting"], States(host));
        await Task.Delay(300);
        Assert.Single(await smtp.MessagesAsync());
    }

    // Traces to: L2-038
    [Fact]
    public async Task What_is_not_unclear_cannot_be_tried_again()
    {
        await using var smtp = await FakeSmtpProcess.StartAsync();
        await using var host = await MailHost.StartAsync(Folder.Path, Tutti, smtp);
        await ProposeAsync(host, asks: false);
        await Poll.UntilAsync(() => States(host) is ["Done"]);
        var action = Database(host).Query("SELECT id FROM actions", row => row.GetString(0)).Single();

        using var answer = await host.Client.PostAsync($"/api/actions/{action}/retry", null);

        Assert.Equal(HttpStatusCode.NotFound, answer.StatusCode);
        Assert.Equal(["Done"], States(host));
        Assert.Empty(await ApprovalsAsync(host));
    }

    /// <summary>Has the bot send an email that the server takes without an answer, and gives how Approvals shows it.</summary>
    private async Task<JsonElement> SendUnclearAsync(RunningHost host, FakeSmtpProcess smtp, bool asks)
    {
        await ProposeAsync(host, asks);
        if (asks)
        {
            await Poll.UntilAsync(async () => (await ApprovalsAsync(host)).Count == 1);
            await ApproveAsync(host, (await ApprovalsAsync(host))[0]);
        }

        await Poll.UntilAsync(async () => (await smtp.MessagesAsync()).Count == 1);
        host.Clock.Advance(TimeSpan.FromSeconds(61));
        await Poll.UntilAsync(() => States(host) is ["Failed"]);
        var shown = Assert.Single(await ApprovalsAsync(host));
        Assert.Equal(JsonValueKind.String, shown.GetProperty("unclearAt").ValueKind);
        return shown;
    }

    private async Task ProposeAsync(RunningHost host, bool asks)
    {
        var bot = await host.CreateBotAsync();
        if (!asks)
        {
            Database(host).Execute("INSERT INTO policy_overrides VALUES ($bot, 'email.send', 'Run')", ("$bot", bot));
        }

        var values = new { to = "a@shop.example", subject = "Hello", body = "Hello" };
        await Tutti.ScriptAsync(new { output = new { actions = new[] { new { kind = "email.send", values, reason = "Test" } }, more = false } });
        await host.SendAsync(bot, "Write to them");
    }

    private static async Task<JsonElement> RetryAsync(RunningHost host, JsonElement shown)
    {
        using var answer = await host.Client.PostAsync($"/api/actions/{shown.GetProperty("actionId").GetGuid()}/retry", null);
        return await answer.EnsureSuccessStatusCode().Content.ReadFromJsonAsync<JsonElement>();
    }

    private static async Task ApproveAsync(RunningHost host, JsonElement request) => (await host.Client.PostAsJsonAsync(
        $"/api/approvals/{request.GetProperty("id").GetGuid()}/approve", new { digest = request.GetProperty("digest").GetString() }))
        .EnsureSuccessStatusCode();

    private static async Task<List<JsonElement>> ApprovalsAsync(RunningHost host) =>
        [.. (await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).EnumerateArray()];

    private static List<string> States(RunningHost host) =>
        Database(host).Query("SELECT state FROM actions ORDER BY rowid", row => row.GetString(0));

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();
}
