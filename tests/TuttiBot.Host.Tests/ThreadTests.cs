using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Secrets;
using TuttiBot.Domain.Chat;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

/// <summary>A message in the UI wakes a bot, which answers through Tutti, and survives a restart.</summary>
public sealed class ThreadTests : HostTest
{
    private const string Reply = "Scripted reply to: Find a synthetic price";

    // Traces to: L2-013
    [Fact]
    public async Task A_message_wakes_the_bot_and_it_replies_through_one_Tutti_job()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();

        await host.SendAsync(bot, "Find a synthetic price");
        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 2);

        Assert.Equal([("Owner", "Find a synthetic price"), ("Bot", Reply)], transcript);
        var job = Assert.Single((await Tutti.JobsAsync()).EnumerateArray());
        var draft = job.GetProperty("draft");
        Assert.True(draft.GetProperty("localOnly").GetBoolean());
        Assert.Equal("high", draft.GetProperty("priority").GetString());
        Assert.Equal("agent:tutti-bot-think", draft.GetProperty("requiredCapabilities")[0].GetString());
        Assert.Contains("Watch synthetic prices", draft.GetProperty("prompt").GetString());
    }

    // Traces to: L2-061
    [Fact]
    [FailureRow("Host restarts")]
    public async Task A_restart_while_the_job_runs_loses_and_repeats_nothing()
    {
        await Tutti.HoldAsync();
        Guid bot;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            await first.SendAsync(bot, "Find a synthetic price");
            await UntilJobsAsync(1);
        }

        await using var second = await SignedInAsync();
        await Tutti.ReleaseAsync();
        var transcript = await second.TranscriptAsync(bot, messages => messages.Count == 2);

        Assert.Equal(Reply, transcript[1].Text);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-062
    [Theory]
    [InlineData("after-think-request")]
    [InlineData("after-step-saved")]
    [InlineData("after-reply")]
    [KeyTest]
    public async Task A_stop_at_each_boundary_gives_one_job_and_one_reply(string boundary)
    {
        var crash = new ThrowingCrashPoint(boundary);
        Guid bot;
        await using (var first = await SignedInAsync(crash))
        {
            bot = await first.CreateBotAsync();
            await first.SendAsync(bot, "Find a synthetic price");
            await crash.Reached.WaitAsync(TimeSpan.FromSeconds(20));
        }

        await using var second = await SignedInAsync();
        await second.TranscriptAsync(bot, messages => messages.Count >= 2);
        await Task.Delay(500);

        var transcript = await second.TranscriptAsync(bot, _ => true);
        Assert.Equal([("Owner", "Find a synthetic price"), ("Bot", Reply)], transcript);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-058
    [Fact]
    [FailureRow("Tutti is stopped")]
    public async Task While_Tutti_does_not_answer_the_message_is_kept_and_sent_later_once()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.FaultAsync(new { kind = "status", status = 502 });

        await host.SendAsync(bot, "Find a synthetic price");
        await Task.Delay(1000);
        host.Clock.Advance(TimeSpan.FromSeconds(10));

        await host.TranscriptAsync(bot, messages => messages.Count == 2);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-060
    [Fact]
    [FailureRow("Model returns invalid JSON")]
    public async Task An_unusable_answer_is_asked_for_once_more_and_then_reported()
    {
        var failed = new { status = "Failed", summary = "The output does not match the schema" };
        await Tutti.ScriptAsync(failed, failed);
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();

        await host.SendAsync(bot, "Hello");
        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 2);

        Assert.Equal("Host", transcript[1].Sender);
        Assert.Equal(2, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-033
    [Fact]
    public async Task An_action_that_must_ask_reaches_no_handler()
    {
        await Tutti.ScriptAsync(new
        {
            output = new
            {
                actions = new object[]
                {
                    new { kind = "email.send", values = new { to = "ana@example.com" }, reason = "Test" },
                    new { kind = "message.owner", values = new { text = "Done." }, reason = "Test" },
                },
                more = false,
            },
        });
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();

        await host.SendAsync(bot, "Send it");
        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 2);

        Assert.Equal("Done.", transcript[1].Text);
    }

    // Traces to: L2-013
    [Fact]
    public async Task A_message_over_4000_characters_is_saved_and_raises_no_job()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();

        await host.SendAsync(bot, new string('a', 4001));
        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 2);

        Assert.Equal(4001, transcript[0].Text.Length);
        Assert.Contains("4,000", transcript[1].Text);
        await Task.Delay(300);
        Assert.Equal(0, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-009
    [Fact]
    public async Task A_refused_prompt_is_explained_then_recovers()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync(purpose: new string('@', 2000));
        var store = (InMemorySecretStore)host.App.Services.GetRequiredService<ISecretStore>();
        store.Available = false;
        await host.SendAsync(bot, "Hello");
        await host.TranscriptAsync(bot, m => m.Count == 2);
        store.Available = true;
        await host.SendAsync(bot, new string('@', 4000));
        var refused = await host.TranscriptAsync(bot, m => m.Count == 4);
        host.App.Services.GetRequiredService<IChatStore>().Add(new Message(
            Guid.NewGuid(), bot, Sender.Bot, MessageChannel.Ui, "Page", default, Untrusted: true));
        await host.SendAsync(bot, "Hi");
        await host.TranscriptAsync(bot, m => m.Count == 7);

        Assert.Contains("switched off", refused[1].Text);
        Assert.Contains("shorter message", refused[3].Text);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
        var page = await host.Client.GetStringAsync($"/api/bots/{bot}/messages");
        Assert.Equal(3, page.Split("\"untrusted\":true").Length);
    }

    private async Task UntilJobsAsync(int count)
    {
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while ((await Tutti.JobsAsync()).GetArrayLength() < count)
        {
            await Task.Delay(50, patience.Token);
        }
    }
}
