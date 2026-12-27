using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;
using TuttiBot.Infrastructure.Data;

namespace TuttiBot.Host.Tests;

public sealed class ActionPolicyTests : HostTest
{
    // Traces to: L2-034
    // Traces to: L2-035
    [Fact]
    public async Task An_override_is_per_bot_and_survives_a_restart()
    {
        object answer = new { output = new { actions = new object[]
        {
            new { kind = "policy.set", values = new { }, reason = "Web" },
            new { kind = "message.owner", values = new { text = "Sent" }, reason = "Test" },
        }, more = false } };
        await Tutti.ScriptAsync(answer, answer);
        Guid alpha, beta;
        await using (var first = await SignedInAsync())
        {
            alpha = await first.CreateBotAsync("A");
            beta = await first.CreateBotAsync("B");
            var database = first.App.Services.GetRequiredService<Database>();
            database.Execute("INSERT INTO policy_defaults (kind, decision) VALUES ('message.owner', 'Ask')");
            database.Execute("INSERT INTO policy_overrides VALUES ($bot, 'message.owner', 'Run')", ("$bot", alpha));
            await first.SendAsync(alpha, "Hi");
            await UntilAsync(database, "Done");
            await first.SendAsync(beta, "Hi");
            await UntilAsync(database, "Done,Waiting");

            var id = database.Query("SELECT id FROM actions WHERE state = 'Waiting'", r => r.Id(0)).Single();
            var store = first.App.Services.GetRequiredService<IActionStore>();
            Assert.False(store.TryTransition(id, ActionState.Waiting, ActionState.Done));
            Assert.False(store.TryTransition(id, ActionState.Running, ActionState.Done));
            store.CompleteWithMessage(id, new(Guid.NewGuid(), beta, default, default, "No", default));
            await UntilAsync(database, "Done,Waiting");

            database.Execute("UPDATE actions SET state = 'Running' WHERE state = 'Done'");
            database.Execute("DELETE FROM messages WHERE sender = 'Bot'");
            database.Execute("UPDATE wake_ups SET state = 'Handling'");
        }

        await using var second = await SignedInAsync();
        var after = second.App.Services.GetRequiredService<Database>();
        await UntilAsync(after, "Done,Done", "SELECT state FROM wake_ups");

        await UntilAsync(after, "Done,Waiting");
        Assert.Equal(2, (await second.TranscriptAsync(alpha, _ => true)).Count);
        Assert.Single(await second.TranscriptAsync(beta, _ => true));
        await UntilAsync(after, "Run", "SELECT decision FROM policy_overrides");
    }

    private static async Task UntilAsync(Database database, string rows, string sql = "SELECT state FROM actions ORDER BY rowid")
    {
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (string.Join(',', database.Query(sql, row => row.GetString(0))) != rows)
        {
            await Task.Delay(50, patience.Token);
        }
    }
}
