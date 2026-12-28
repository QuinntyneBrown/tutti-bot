using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Records;
using TuttiBot.Domain.Records;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class FollowUpTests : HostTest
{
    private static readonly TimeSpan Day = TimeSpan.FromDays(1);

    // Traces to: L2-023, L2-005
    [Fact]
    public async Task A_due_birthday_wakes_each_follow_up_bot_once_a_year()
    {
        await using var host = await SignedInAsync();
        var (scout, finch, other) = (await host.CreateBotAsync("Scout"), await host.CreateBotAsync("Finch"), await host.CreateBotAsync("Ledger"));
        var today = Today(host);
        Save(host, Birthday(today.AddDays(8).AddYears(-70), new(today.AddDays(1), [scout, finch])));

        await PassAsync(host, TimeSpan.FromMinutes(6));
        Assert.Empty(Reported(host));

        await PassAsync(host, Day);
        await Poll.UntilAsync(() => Reported(host).Count == 2);
        await PassAsync(host, Day);
        Assert.Equal(new[] { scout, finch }.Order(), Reported(host).Order());
        Assert.DoesNotContain(other, Reported(host));
        var prompts = (await Tutti.JobsAsync()).EnumerateArray().Select(job => job.GetProperty("draft").GetProperty("prompt").GetString()!);
        Assert.Contains(prompts, prompt => prompt.Contains($"is due since {today.AddDays(1):yyyy-MM-dd}") && prompt.Contains("Nana’s birthday"));

        await PassAsync(host, 365 * Day);
        await Poll.UntilAsync(() => Reported(host).Count == 4);
        await PassAsync(host, TimeSpan.FromMinutes(6));
        Assert.Equal(4, Reported(host).Count);
    }

    // Traces to: L2-005, L2-062
    [Fact]
    public async Task A_restart_does_not_remind_twice_and_a_new_day_does()
    {
        Guid bot;
        LifeEvent birthday;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            birthday = Birthday(Today(first).AddDays(3), new(Today(first), [bot])) with { Yearly = false };
            Save(first, birthday);
            await PassAsync(first, TimeSpan.FromMinutes(6));
            await Poll.UntilAsync(() => Reported(first).Count == 1);
        }

        await using var host = await SignedInAsync();
        await PassAsync(host, TimeSpan.FromMinutes(6));
        Assert.Single(Reported(host));

        Save(host, birthday with { FollowUp = new(Today(host).AddDays(1), [bot]) });
        await PassAsync(host, TimeSpan.FromMinutes(6));
        Assert.Single(Reported(host));
        await PassAsync(host, Day);
        await Poll.UntilAsync(() => Reported(host).Count == 2);

        // Without a follow-up day it is closed.
        Save(host, birthday with { FollowUp = null });
        await PassAsync(host, Day);
        Assert.Equal(2, Reported(host).Count);
    }

    // Traces to: L2-005
    [Fact]
    public async Task An_active_goal_is_followed_up_once_and_a_done_one_never()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        foreach (var status in new[] { "Active", "Done" })
        {
            (await host.Client.PostAsJsonAsync(
                $"/api/bots/{bot}/goals", new { title = $"{status} goal", description = "", status, followUpOn = Today(host) })).EnsureSuccessStatusCode();
        }

        await PassAsync(host, TimeSpan.FromMinutes(6));
        await Poll.UntilAsync(() => Reported(host).Count == 1);
        await PassAsync(host, TimeSpan.FromMinutes(6));

        Assert.Single(Reported(host));
        Assert.Equal([1], Database(host).Query("SELECT COUNT(*) FROM wake_ups WHERE changes LIKE '%Active goal%'", row => row.GetInt32(0)));
    }

    // Traces to: L2-023, L2-009
    [Fact]
    public async Task A_due_record_from_outside_text_is_given_as_data()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        Save(host, Birthday(Today(host), new(Today(host), [bot])) with { Untrusted = true, Title = "Text of a page" });

        await PassAsync(host, TimeSpan.FromMinutes(6));

        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);
        var prompt = (await Tutti.JobsAsync())[0].GetProperty("draft").GetProperty("prompt").GetString()!;
        Assert.Matches("source=\"shared record\">> [^<]*Text of a page", prompt);
        Assert.Equal([1], Database(host).Query("SELECT tainted FROM wake_ups", row => row.GetInt32(0)));
    }

    private static LifeEvent Birthday(DateOnly date, FollowUp followUp) =>
        new(Guid.NewGuid(), date, "Nana’s birthday", "", true, [], followUp, null, "This app", DateTimeOffset.UnixEpoch);

    private static void Save(RunningHost host, SharedRecord record) =>
        Assert.True(host.App.Services.GetRequiredService<IRecordStore>().TrySave(record, null, host.Clock.GetUtcNow()));

    private static async Task PassAsync(RunningHost host, TimeSpan time)
    {
        // The heartbeat counts from when it first saw the bot.
        await Task.Delay(300);
        host.Clock.Advance(time);
        await Task.Delay(300);
    }

    private static DateOnly Today(RunningHost host) => DateOnly.FromDateTime(host.Clock.GetLocalNow().DateTime);

    /// <summary>The bot of each wake-up that a follow-up raised.</summary>
    private static List<Guid> Reported(RunningHost host) => Database(host).Query(
        "SELECT bot_id FROM wake_ups WHERE changes LIKE '%follow-up is due%'", row => Guid.Parse(row.GetString(0)));

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();
}
