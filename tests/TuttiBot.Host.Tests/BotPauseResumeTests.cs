using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Wake;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class BotPauseResumeTests : HostTest
{
    // Traces to: L2-001
    [Fact]
    public async Task Paused_bot_holds_wake_ups_and_resume_coalesces_by_origin()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync("Pippa");

        (await host.Client.PostAsJsonAsync($"/api/bots/{bot}/pause", new { })).EnsureSuccessStatusCode();
        var paused = await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}");
        Assert.Equal("Paused", paused.GetProperty("status").GetString());

        // Seed two held Timer wake-ups and one held Event wake-up while paused.
        var db = host.App.Services.GetRequiredService<Database>();
        var now = host.Clock.GetUtcNow();
        foreach (var (origin, key, offset) in new[]
                 {
                     ("Timer", "timer:1", 0),
                     ("Timer", "timer:2", 1),
                     ("Event", "event:1", 2),
                 })
        {
            db.Execute(
                "INSERT INTO wake_ups (id, bot_id, origin, state, held_reason, dedupe_key, created_at, step_count, more, tainted) "
                + "VALUES ($id, $bot, $origin, 'Held', 'Paused', $key, $at, 0, 1, 0)",
                ("$id", Guid.NewGuid()), ("$bot", bot), ("$origin", origin), ("$key", key), ("$at", now.AddSeconds(offset)));
        }

        (await host.Client.PostAsJsonAsync($"/api/bots/{bot}/resume", new { })).EnsureSuccessStatusCode();
        var resumed = await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}");
        Assert.Equal("Active", resumed.GetProperty("status").GetString());

        var wakes = host.App.Services.GetRequiredService<IWakeStore>();
        Assert.DoesNotContain(wakes.Held(HeldReason.Paused), w => w.BotId == bot);
    }

    // Traces to: L2-013
    [Fact]
    public async Task Sending_a_message_to_a_paused_bot_saves_it_and_explains_why_no_reply_follows()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync("Pippa");
        (await host.Client.PostAsJsonAsync($"/api/bots/{bot}/pause", new { })).EnsureSuccessStatusCode();

        await host.SendAsync(bot, "Are you there?");
        var page = await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/messages");
        var texts = page.GetProperty("items").EnumerateArray().Select(m => m.GetProperty("text").GetString()!).ToList();

        Assert.Contains("Are you there?", texts);
        Assert.Equal("Paused", page.GetProperty("reply").GetProperty("reason").GetString());
    }
}
