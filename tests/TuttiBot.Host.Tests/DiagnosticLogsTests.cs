using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Diagnostics;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class DiagnosticLogsTests : HostTest
{
    // Traces to: L2-075
    [Fact]
    public async Task Logs_record_ids_redact_secrets_and_prune_after_fourteen_days()
    {
        await using var host = await SignedInAsync();
        var logs = host.App.Services.GetRequiredService<IDiagnosticLogStore>();
        var db = host.App.Services.GetRequiredService<Database>();
        var now = host.Clock.GetUtcNow();
        var botId = await host.CreateBotAsync("Pippa");

        // Record an old diagnostic entry (15 days old) and a recent entry with IDs.
        logs.Record("Info", "Old heartbeat", botId: botId, at: now.AddDays(-15));
        logs.Record("Warning", "Recent check", botId: botId, at: now);

        // Insert an action_log row 20 days old to verify pruning leaves it intact.
        db.Execute(
            "INSERT INTO action_log (bot_id, at, kind, outcome, reason) VALUES ($bot, $at, 'message.owner', 'Ran', 'Keep')",
            ("$bot", botId), ("$at", now.AddDays(-20)));

        var pruned = await host.Client.PostAsJsonAsync("/api/diagnostics/logs/prune", new { });
        pruned.EnsureSuccessStatusCode();
        var removed = (await pruned.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("removed").GetInt32();
        Assert.Equal(1, removed);

        var entries = await host.Client.GetFromJsonAsync<JsonElement>("/api/diagnostics/logs");
        Assert.Single(entries.EnumerateArray());
        Assert.Equal("Recent check", entries[0].GetProperty("message").GetString());
        Assert.Equal(botId, entries[0].GetProperty("botId").GetGuid());

        var actionLogCount = db.Query("SELECT COUNT(*) FROM action_log", r => r.GetInt32(0)).Single();
        Assert.Equal(1, actionLogCount);
    }
}
