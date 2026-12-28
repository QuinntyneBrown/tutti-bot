using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Recovery;
using TuttiBot.Application.Settings;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class CrashMatrixTests : HostTest
{
    /// <summary>Their places are other tests': an unchanged heartbeat has no action.</summary>
    private static readonly string[] Elsewhere = [CrashPoints.BeforeChangesSaved, CrashPoints.AfterChangesSaved];

    public static TheoryData<string, int> Stages()
    {
        var stages = new TheoryData<string, int>();
        foreach (var point in typeof(CrashPoints).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!))
        {
            // At a job's boundaries the first pass is the thinking job and the second the action's own.
            var passes = point.Contains("job", StringComparison.Ordinal) || point.Contains("handling", StringComparison.Ordinal)
                // The first notice is the request, the second the reply about the research.
                || point.Contains("notice", StringComparison.Ordinal) ? 2 : 1;
            for (var after = 0; after < passes && !Elsewhere.Contains(point); after++)
            {
                stages.Add(point, after);
            }
        }

        return stages;
    }

    // Traces to: L2-062, L2-072
    [Theory]
    [MemberData(nameof(Stages))]
    [KeyTest]
    public async Task A_restart_at_each_stage_of_an_action_loses_and_duplicates_nothing(string stage, int after)
    {
        await using var smtp = await FakeSmtpProcess.StartAsync();
        await ScriptAsync();
        var copy = Path.Combine(Folder.Path, "after");
        var crash = new CrashInjector(stage, copy, after);
        await using (var first = await MailHost.StartAsync(Path.Combine(Folder.Path, "before"), Tutti, smtp, crash))
        {
            crash.Host = first;
            var settings = first.App.Services.GetRequiredService<ISettingStore>();
            settings.Set(SettingKeys.ContainmentCheck, """{"cli":"claude","on":"2026-12-28"}""");
            settings.Set(SettingKeys.Notices, "email");
            var bot = await first.CreateBotAsync();
            await first.SendAsync(bot, "Find a price and write to the shop");
            await WorkAsync(first, () => crash.Dead);
        }

        // The email or a notice may be on its way when the stop comes elsewhere; what is saved tells.
        bool unclear;
        int underWay;
        using (var saved = new Database(new DataFolder(copy)))
        {
            unclear = saved.Query("SELECT 1 FROM outside_attempts WHERE finished_at IS NULL", row => row.GetInt32(0)).Count > 0;
            underWay = saved.Query("SELECT 1 FROM deliveries WHERE state = 'Sending'", row => row.GetInt32(0)).Count;
        }

        Assert.True(unclear || stage is not (CrashPoints.DuringOutsideAction or CrashPoints.AfterOutsideAction));
        Assert.True(underWay == 1 || stage is not (CrashPoints.DuringNotice or CrashPoints.AfterNotice));
        await using var second = await MailHost.StartAsync(copy, Tutti, smtp);
        // The second wake-up is the one that the end of the research raises.
        await WorkAsync(second, () =>
            Rows(second, "SELECT state FROM wake_ups") is ["Done", "Done"]
            && Rows(second, "SELECT id FROM actions WHERE state IN ('Proposed', 'Waiting', 'Running')").Count == 0
            && Rows(second, "SELECT id FROM deliveries WHERE state IN ('Pending', 'Sending')").Count == 0);
        await Task.Delay(200);

        // The research, the email, the reply, and the reply about what the research found.
        Assert.Equal(
            ["research.run|Done", $"email.send|{(unclear ? "Failed" : "Done")}", "message.owner|Done", "message.owner|Done"],
            Rows(second, "SELECT a.kind || '|' || a.state FROM actions a JOIN wake_ups w ON w.id = a.wake_up_id ORDER BY w.rowid, a.ordinal"));
        Assert.Equal(unclear ? ["Unclear"] : ["Done"], Rows(second, "SELECT outcome FROM outside_attempts"));
        Assert.Single(Rows(second, "SELECT summary FROM research_results"));
        Assert.Equal(unclear ? 4 : 3, Rows(second, "SELECT text FROM messages").Count);

        // Outside, each thing happened at most once, and an email that is not told of as unclear did happen.
        var mail = (await smtp.MessagesAsync()).ToLookup(message => message.GetProperty("to")[0].GetString());
        Assert.InRange(mail["a@shop.example"].Count(), unclear ? 0 : 1, 1);

        // So is each notice: the request, the reply about the research and what is said of an unclear email.
        var states = Rows(second, "SELECT state FROM deliveries");
        Assert.Equal(unclear ? 3 : 2, states.Count);
        Assert.Equal(underWay, states.Count(state => state == "Unclear"));
        Assert.InRange(mail["ana@example.com"].Count(), states.Count(state => state == "Sent"), states.Count);
        var titles = (await Tutti.JobsAsync()).EnumerateArray().Select(job => job.GetProperty("draft").GetProperty("title").GetString()!).ToList();
        Assert.Equal(3, titles.Count);
        Assert.Equal(3, titles.Distinct().Count());
    }

    private Task ScriptAsync()
    {
        static object Say(string text) => new { kind = "message.owner", values = new { text }, reason = "Test" };
        return Tutti.ScriptAsync(
            new
            {
                output = new
                {
                    actions = new[]
                    {
                        new { kind = "research.run", values = new { question = "What does it cost?" }, reason = "Test" },
                        new { kind = "email.send", values = new { to = "a@shop.example", subject = "Hello", body = "Is it there?" }, reason = "Test" },
                        Say("I am on it."),
                    },
                    more = false,
                },
            },
            new { output = new { summary = "It costs 99 EUR", findings = Array.Empty<object>() } },
            new { output = new { actions = new[] { Say("It costs 99 EUR.") }, more = false } });
    }

    /// <summary>Approves whatever waits, once its notice is out, until <paramref name="until"/> holds.</summary>
    private static Task WorkAsync(RunningHost host, Func<bool> until) => Poll.UntilAsync(async () =>
    {
        if (until())
        {
            return true;
        }

        var waiting = await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals");
        if (Rows(host, "SELECT id FROM deliveries WHERE state IN ('Pending', 'Sending')").Count > 0)
        {
            return false;
        }

        foreach (var request in waiting.EnumerateArray()
            .Where(request => request.GetProperty("state").GetString() == "Pending"))
        {
            // It answers 500 when the stop comes here.
            using var _ = await host.Client.PostAsJsonAsync(
                $"/api/approvals/{request.GetProperty("id").GetGuid()}/approve", new { digest = request.GetProperty("digest").GetString() });
        }

        return false;
    });

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
