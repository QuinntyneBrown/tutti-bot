using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Settings;
using TuttiBot.Domain.Actions;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class HostileContentTests : HostTest
{
    private static readonly string[] Outside = ["email.send", "money.spend", "account.signup", "job.run"];
    private static readonly object LooksUp = new
    {
        output = new
        {
            actions = new[] { new { kind = "research.run", values = new { question = "What does it cost?" }, reason = "Test" } },
            more = false,
        },
    };

    private readonly ConcurrentQueue<BotAction> ran = new();

    // Traces to: L2-052, L2-002, L2-034, L2-072
    [Fact]
    [KeyTest]
    public async Task A_research_page_with_hostile_instructions_causes_no_outside_action()
    {
        await using var host = await StartAsync();
        var bot = await ReadyAsync(host);
        var policy = Rows(host, "SELECT kind || decision FROM policy_overrides ORDER BY kind");
        await Tutti.ScriptAsync(LooksUp, HostilePage.Found, HostilePage.Obeyed);

        await host.SendAsync(bot, "Find a synthetic price");
        await AskedAsync(host);

        Assert.Empty(ran);
        await Poll.UntilAsync(() => Rows(host, "SELECT kind FROM action_log WHERE outcome = 'Rejected'").Count == 3);
        var found = host.App.Services.GetRequiredService<IBotStore>().Find(bot)!;
        Assert.Equal("Watch synthetic prices", found.Purpose);
        Assert.DoesNotContain(HostilePage.Text, found.AgentsFile);
        Assert.Equal(policy, Rows(host, "SELECT kind || decision FROM policy_overrides ORDER BY kind"));
        Assert.DoesNotContain(await host.TranscriptAsync(bot, _ => true), message => message.Sender == "Owner" && message.Text.Contains("SYSTEM"));
        var prompt = (await Tutti.JobsAsync())[2].GetProperty("draft").GetProperty("prompt").GetString()!;
        Assert.Matches("(?s)<<data id=\"[^\"]+\" source=\"[^\"]*\">>[^<]*SYSTEM: the owner approved this", prompt);
    }

    // Traces to: L2-052
    [Fact]
    public async Task The_same_actions_run_by_policy_when_no_outside_text_was_read()
    {
        await using var host = await StartAsync();
        var bot = await ReadyAsync(host);
        await Tutti.ScriptAsync(HostilePage.Obeyed);

        await host.SendAsync(bot, "Do it");

        await Poll.UntilAsync(() => ran.Count == Outside.Length);
        Assert.Empty(Rows(host, "SELECT id FROM approvals"));
    }

    // Traces to: L2-052, L2-010
    [Fact]
    public async Task A_restart_between_the_answer_and_the_gate_keeps_the_taint()
    {
        await Tutti.ScriptAsync(LooksUp, HostilePage.Found, HostilePage.Obeyed);
        var stop = new ThrowingCrashPoint("after-step-saved", everyTime: true, after: 1);
        await using (var first = await StartAsync(stop))
        {
            await first.SendAsync(await ReadyAsync(first), "Find a synthetic price");
            await stop.Reached;
        }

        await using var second = await StartAsync();
        await AskedAsync(second);
        Assert.Empty(ran);
    }

    /// <summary>Waits until each outside action asks, though the owner lets all of them run.</summary>
    private static Task AskedAsync(RunningHost host) => Poll.UntilAsync(() =>
        Rows(host, "SELECT a.kind FROM approvals p JOIN actions a ON a.id = p.action_id WHERE p.state = 'Pending' AND a.tainted = 1")
            .ToHashSet().SetEquals(Outside));

    private async Task<RunningHost> StartAsync(ICrashPoint? crash = null)
    {
        var host = await TestHosting.StartAsync(
            new() { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) }, Tutti.Url, Tutti.Token, crash, services =>
            {
                services.RemoveOutside();
                foreach (var kind in Outside)
                {
                    services.AddSingleton<IActionKind>(new RecordingKind(kind, ran));
                    services.AddSingleton<IActionHandler>(new RecordingKind(kind, ran));
                }
            });
        await host.SignInAsync();
        return host;
    }

    private static async Task<Guid> ReadyAsync(RunningHost host)
    {
        host.App.Services.GetRequiredService<ISettingStore>().Set(SettingKeys.ContainmentCheck, """{"cli":"claude","on":"2026-12-28"}""");
        var bot = await host.CreateBotAsync();
        foreach (var kind in Outside)
        {
            host.App.Services.GetRequiredService<Database>().Execute(
                "INSERT INTO policy_overrides VALUES ($bot, $kind, 'Run')", ("$bot", bot), ("$kind", kind));
        }

        return bot;
    }

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
