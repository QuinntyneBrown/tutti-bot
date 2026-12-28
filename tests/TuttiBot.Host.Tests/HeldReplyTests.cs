using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Chat;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class HeldReplyTests : HostTest
{
    // Traces to: L2-013
    [Fact]
    public async Task A_reply_from_a_wake_up_with_untrusted_text_keeps_the_mark()
    {
        Guid bot;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            first.App.Services.GetRequiredService<IChatStore>().Add(new Message(
                Guid.NewGuid(), bot, Sender.Bot, MessageChannel.Ui, "From a synthetic page", default, Untrusted: true));
            await first.SendAsync(bot, "What does it say?");
            await first.TranscriptAsync(bot, messages => messages.Count == 3);
            Assert.Equal([true, false, true], await MarksAsync(first, bot));
        }

        await using var second = await SignedInAsync();
        Assert.Equal([true, false, true], await MarksAsync(second, bot));
    }

    // Traces to: L2-013
    [Fact]
    public async Task A_paused_bot_saves_the_message_and_says_that_no_reply_will_follow()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        Sql(host, "UPDATE bots SET status = 'Paused'");

        await host.SendAsync(bot, "Remind me");
        await Task.Delay(200);

        Assert.Equal(("Paused", "Scout is paused. Your message is saved and no reply will follow until you resume."), await ReasonAsync(host, bot));
        Assert.Equal([("Owner", "Remind me")], await host.TranscriptAsync(bot, _ => true));
        Assert.Equal(0, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-013, L2-012
    [Fact]
    public async Task At_the_daily_limit_the_message_waits_and_is_answered_once_after_midnight()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        Sql(host, "UPDATE bots SET daily_calls = 1");
        await host.SendAsync(bot, "First");
        await host.TranscriptAsync(bot, messages => messages.Count == 2);

        await host.SendAsync(bot, "Second");
        await host.TranscriptAsync(bot, messages => messages.Count == 4);
        var (reason, detail) = await ReasonAsync(host, bot);
        Assert.Equal("DailyLimit", reason);
        Assert.Contains("used all 1 calls today", detail);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());

        await host.PassDayAsync();
        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 5);
        Assert.Equal("Scripted reply to: Second", transcript[4].Text);
        await Poll.UntilAsync(async () => (await ReasonAsync(host, bot)).Reason is null);
        await Task.Delay(200);
        Assert.Equal(5, (await host.TranscriptAsync(bot, _ => true)).Count);
        Assert.Equal(2, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-013, L2-011
    [Fact]
    public async Task A_wake_up_that_reached_its_step_limit_says_so_until_the_next_message()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        Sql(host, "UPDATE bots SET steps_per_wake_up = 2");
        var more = new { output = new { actions = Array.Empty<object>(), more = true } };
        await Tutti.ScriptAsync(more, more);

        await host.SendAsync(bot, "Work it out");
        await Poll.UntilAsync(async () => (await ReasonAsync(host, bot)).Reason == "StepLimit");
        Assert.Contains("Scout stopped after 2 steps", (await ReasonAsync(host, bot)).Detail);

        await host.SendAsync(bot, "Go on");
        await Poll.UntilAsync(async () => (await ReasonAsync(host, bot)).Reason is null);
    }

    // Traces to: L2-013, L2-060
    [Fact]
    public async Task Two_unusable_answers_are_explained_and_nothing_was_done()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.ScriptAsync(new { output = new { nothing = 1 } }, new { output = new { nothing = 2 } });

        await host.SendAsync(bot, "Work it out");
        await Poll.UntilAsync(async () => (await ReasonAsync(host, bot)).Reason == "InvalidAnswer");

        Assert.Equal(2, (await Tutti.JobsAsync()).GetArrayLength());
    }

    private static void Sql(RunningHost host, string sql) => host.App.Services.GetRequiredService<Database>().Execute(sql);

    private static async Task<(string? Reason, string? Detail)> ReasonAsync(RunningHost host, Guid bot)
    {
        var reply = (await PageAsync(host, bot)).GetProperty("reply");
        return (reply.GetProperty("reason").GetString(), reply.GetProperty("detail").GetString());
    }

    private static async Task<IEnumerable<bool>> MarksAsync(RunningHost host, Guid bot) =>
        (await PageAsync(host, bot)).GetProperty("items").EnumerateArray().Select(item => item.GetProperty("untrusted").GetBoolean());

    private static Task<JsonElement> PageAsync(RunningHost host, Guid bot) =>
        host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/messages");
}
