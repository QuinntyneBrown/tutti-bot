using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class BotDeleteTests : HostTest
{
    // Traces to: L2-001, L2-040
    [Fact]
    public async Task Deleting_a_bot_erases_private_data_and_keeps_shared_records_and_redacted_action_log()
    {
        await using var host = await SignedInAsync();
        var victim = await host.CreateBotAsync("Victim");
        var survivor = await host.CreateBotAsync("Survivor");

        // Shared contact remains after deletion.
        (await host.Client.PostAsJsonAsync("/api/records/contacts", new { values = new { type = "contact", name = "Shared Friend" } }))
            .EnsureSuccessStatusCode();

        // Private memory for both bots.
        var db = host.App.Services.GetRequiredService<Database>();
        var now = host.Clock.GetUtcNow();
        db.Execute("INSERT INTO memories (id, bot_id, type, text, owner_corrected, created_at, updated_at) VALUES ($id, $bot, 'Fact', 'Victim secret', 0, $at, $at)",
            ("$id", Guid.NewGuid()), ("$bot", victim), ("$at", now));
        db.Execute("INSERT INTO memories (id, bot_id, type, text, owner_corrected, created_at, updated_at) VALUES ($id, $bot, 'Fact', 'Survivor secret', 0, $at, $at)",
            ("$id", Guid.NewGuid()), ("$bot", survivor), ("$at", now));

        // Action log entry for the victim.
        db.Execute("INSERT INTO action_log (bot_id, at, kind, content, reason, outcome) VALUES ($bot, $at, 'message.owner', 'Sensitive text', 'Private reason', 'Done')",
            ("$bot", victim), ("$at", now));

        var deleted = await host.Client.DeleteAsync($"/api/bots/{victim}");
        var body = await deleted.Content.ReadAsStringAsync();
        Assert.True(deleted.StatusCode == HttpStatusCode.NoContent, $"Got {deleted.StatusCode}: {body}");
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.GetAsync($"/api/bots/{victim}")).StatusCode);

        // Victim private memories erased; survivor untouched.
        Assert.Equal(0, db.Query("SELECT COUNT(*) FROM memories WHERE bot_id = $bot", r => r.GetInt32(0), ("$bot", victim)).Single());
        Assert.Equal(1, db.Query("SELECT COUNT(*) FROM memories WHERE bot_id = $bot", r => r.GetInt32(0), ("$bot", survivor)).Single());

        // Shared record still present.
        var contacts = await host.Client.GetFromJsonAsync<JsonElement>("/api/records/contacts");
        Assert.Contains(contacts.GetProperty("rows").EnumerateArray(), r => r.GetProperty("name").GetString() == "Shared Friend");

        // Action log row kept with content and reason redacted (NULL per ActionLogRow contract).
        var logRow = db.Query("SELECT kind, content, reason, outcome FROM action_log WHERE bot_id = $bot",
            r => (r.GetString(0), r.IsDBNull(1) ? null : r.GetString(1), r.IsDBNull(2) ? null : r.GetString(2), r.GetString(3)), ("$bot", victim)).Single();
        Assert.Equal(("message.owner", (string?)null, (string?)null, "Done"), logRow);
        var logView = await host.Client.GetFromJsonAsync<JsonElement>("/api/log");
        var entry = Assert.Single(logView.GetProperty("items").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, entry.GetProperty("title").ValueKind);
        Assert.Equal(JsonValueKind.Null, entry.GetProperty("bot").ValueKind);
    }
}
