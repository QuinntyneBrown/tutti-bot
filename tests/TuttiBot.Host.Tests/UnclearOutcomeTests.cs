using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class UnclearOutcomeTests : HostTest
{
    private const string Unclear = "The email may or may not have been sent, so its outcome is unclear. It won’t be sent again by itself.";

    // Traces to: L2-038
    [Fact]
    public async Task A_restart_during_a_send_marks_it_unclear_and_sends_nothing()
    {
        await using var smtp = await FakeSmtpProcess.StartAsync();
        var crash = new ThrowingCrashPoint("during-outside-action");
        await using (var first = await StartAsync(smtp, crash))
        {
            await SendAsync(first);
            await crash.Reached.WaitAsync(TimeSpan.FromSeconds(20));
        }

        for (var start = 0; start < 2; start++)
        {
            await using var again = await StartAsync(smtp);
            await Task.Delay(300);
            Assert.Equal(["Failed|Unclear"], Outcomes(again));
            Assert.Equal([Unclear], Said(again));
        }

        Assert.Empty(await smtp.MessagesAsync());
    }

    // Traces to: L2-038
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_message_that_was_handed_over_without_an_answer_is_unclear(bool timeout)
    {
        await using var smtp = await FakeSmtpProcess.StartAsync(silent: true);
        await using (var host = await StartAsync(smtp))
        {
            await SendAsync(host);
            await Poll.UntilAsync(async () => (await smtp.MessagesAsync()).Count == 1);
            Assert.Equal(["Running|"], Outcomes(host));
            if (timeout)
            {
                host.Clock.Advance(TimeSpan.FromSeconds(61));
                await Poll.UntilAsync(() => Outcomes(host) is ["Failed|Unclear"]);
            }
        }

        await using var again = await StartAsync(smtp);
        await Task.Delay(300);
        Assert.Equal(["Failed|Unclear"], Outcomes(again));
        Assert.Equal(
            ["Failed|Unclear|Run"],
            again.App.Services.GetRequiredService<Database>().Query("SELECT outcome || '|' || detail || '|' || policy_result FROM action_log", row => row.GetString(0)));
        Assert.Equal([Unclear], Said(again));
        Assert.Single(await smtp.MessagesAsync());
    }

    // Traces to: L2-038, L2-062
    [Theory]
    [InlineData("before-outside-action")]
    [InlineData("none")]
    public async Task A_send_that_had_not_begun_is_made_once_and_one_that_is_done_never_again(string boundary)
    {
        await using var smtp = await FakeSmtpProcess.StartAsync();
        var crash = new ThrowingCrashPoint(boundary);
        await using (var first = await StartAsync(smtp, crash))
        {
            await SendAsync(first);
            await (boundary == "none" ? Poll.UntilAsync(() => Outcomes(first) is ["Done|Done"]) : crash.Reached.WaitAsync(TimeSpan.FromSeconds(20)));
        }

        for (var start = 0; start < 2; start++)
        {
            await using var again = await StartAsync(smtp);
            await Poll.UntilAsync(() => Outcomes(again) is ["Done|Done"]);
            Assert.Empty(Said(again));
        }

        Assert.Single(await smtp.MessagesAsync());
    }

    private Task<RunningHost> StartAsync(FakeSmtpProcess smtp, ThrowingCrashPoint? crash = null) => MailHost.StartAsync(Folder.Path, Tutti, smtp, crash);

    /// <summary>Lets the bot send without asking, so that the test is about the send alone.</summary>
    private async Task SendAsync(RunningHost host)
    {
        var bot = await host.CreateBotAsync();
        Database(host).Execute("INSERT INTO policy_overrides VALUES ($bot, 'email.send', 'Run')", ("$bot", bot));
        var values = new { to = "a@shop.example", subject = "Hello", body = "Hello" };
        await Tutti.ScriptAsync(new { output = new { actions = new[] { new { kind = "email.send", values, reason = "Test" } }, more = false } });
        await host.SendAsync(bot, "Write to them");
    }

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private static List<string> Outcomes(RunningHost host) => Database(host).Query(
        "SELECT a.state || '|' || COALESCE(o.outcome, '') FROM actions a JOIN outside_attempts o ON o.action_id = a.id", row => row.GetString(0));

    private static List<string> Said(RunningHost host) =>
        Database(host).Query("SELECT text FROM messages WHERE sender = 'Host'", row => row.GetString(0));
}
