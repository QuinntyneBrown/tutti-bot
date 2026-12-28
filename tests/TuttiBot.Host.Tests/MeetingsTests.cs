using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Meetings;
using TuttiBot.Domain.Engine;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class MeetingsTests : HostTest
{
    // Traces to: L2-025
    [Fact]
    public async Task Start_requires_two_bots_and_isolates_turn_prompts_per_bot()
    {
        await using var host = await SignedInAsync();
        var one = await host.CreateBotAsync("Pippa");
        Assert.Equal(HttpStatusCode.BadRequest, (await host.Client.PostAsJsonAsync("/api/meetings", new { title = "Solo", botIds = new[] { one } })).StatusCode);

        var two = await host.CreateBotAsync("Bram");
        var store = host.App.Services.GetRequiredService<IMeetingStore>();
        store.SaveParticipantMemory(one, "Pippa-only secret code", host.Clock.GetUtcNow());
        store.SaveParticipantMemory(two, "Bram-only secret code", host.Clock.GetUtcNow());

        var started = await host.Client.PostAsJsonAsync("/api/meetings", new { title = "Trip", botIds = new[] { one, two } });
        started.EnsureSuccessStatusCode();
        var id = (await started.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        (await host.Client.PostAsJsonAsync($"/api/meetings/{id}/messages", new { text = "Where should we stay?" })).EnsureSuccessStatusCode();

        var service = host.App.Services.GetRequiredService<MeetingService>();
        var bots = host.App.Services.GetRequiredService<IBotStore>();
        var meeting = store.Find(id)!;
        var pippaPrompt = service.BuildTurnPrompt(meeting, bots.Find(one)!);
        var bramPrompt = service.BuildTurnPrompt(meeting, bots.Find(two)!);

        Assert.Contains("Pippa-only secret code", pippaPrompt);
        Assert.DoesNotContain("Bram-only secret code", pippaPrompt);
        Assert.Contains("Where should we stay?", pippaPrompt);

        Assert.Contains("Bram-only secret code", bramPrompt);
        Assert.DoesNotContain("Pippa-only secret code", bramPrompt);
        Assert.Contains("Where should we stay?", bramPrompt);
    }

    // Traces to: L2-025
    [Fact]
    public async Task A_bot_at_its_daily_limit_is_skipped_with_a_visible_reason()
    {
        await using var host = await SignedInAsync();
        var one = await host.CreateBotAsync("Pippa");
        var two = await host.CreateBotAsync("Bram");
        host.App.Services.GetRequiredService<Database>()
            .Execute("UPDATE bots SET daily_calls = 0 WHERE id = $id", ("$id", one));

        var started = await host.Client.PostAsJsonAsync("/api/meetings", new { title = "Limit Check", botIds = new[] { one, two } });
        started.EnsureSuccessStatusCode();
        var id = (await started.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        (await host.Client.PostAsJsonAsync($"/api/meetings/{id}/messages", new { text = "Hello?" })).EnsureSuccessStatusCode();

        var detail = await host.Client.GetFromJsonAsync<JsonElement>($"/api/meetings/{id}");
        var pippa = detail.GetProperty("participants").EnumerateArray().First(p => p.GetProperty("botId").GetGuid() == one);
        Assert.Contains("limit", pippa.GetProperty("skipReason").GetString(), StringComparison.OrdinalIgnoreCase);
        Assert.Contains(detail.GetProperty("messages").EnumerateArray(), m =>
            m.GetProperty("text").GetString()!.Contains("Skipped:", StringComparison.Ordinal));
    }

    // Traces to: L2-025
    [Fact]
    public async Task Ending_writes_one_minutes_record_extracts_private_memories_and_is_idempotent()
    {
        await using var host = await SignedInAsync();
        var one = await host.CreateBotAsync("Pippa");
        var two = await host.CreateBotAsync("Bram");
        var three = await host.CreateBotAsync("Tessa");
        var started = await host.Client.PostAsJsonAsync("/api/meetings", new { title = "Budget", botIds = new[] { one, two, three } });
        started.EnsureSuccessStatusCode();
        var id = (await started.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        (await host.Client.PostAsJsonAsync($"/api/meetings/{id}/messages", new { text = "Keep the budget under 500." })).EnsureSuccessStatusCode();
        (await host.Client.PostAsJsonAsync($"/api/meetings/{id}/end", new { })).EnsureSuccessStatusCode();

        var service = host.App.Services.GetRequiredService<MeetingService>();
        service.CompleteMinutes(id, "Agreed to keep the budget under 500.");
        // Simulate restart / repeated completion.
        service.CompleteMinutes(id, "Duplicate attempt should be ignored.");

        var allMinutes = await host.Client.GetFromJsonAsync<JsonElement>("/api/minutes");
        var matching = allMinutes.EnumerateArray().Where(m => m.GetProperty("meetingId").GetGuid() == id).ToList();
        Assert.Single(matching);
        var text = matching[0].GetProperty("text").GetString()!;
        Assert.Contains("Pippa, Bram, Tessa", text);
        Assert.Contains("Agreed to keep the budget under 500.", text);

        // Each participant got its own private memory copy.
        var db = host.App.Services.GetRequiredService<Database>();
        var pippaRows = db.Query("SELECT id FROM memories WHERE bot_id = $bot", r => r.GetGuid(0), ("$bot", one));
        var bramRows = db.Query("SELECT id FROM memories WHERE bot_id = $bot", r => r.GetGuid(0), ("$bot", two));
        var tessaRows = db.Query("SELECT id FROM memories WHERE bot_id = $bot", r => r.GetGuid(0), ("$bot", three));
        Assert.Single(pippaRows);
        Assert.Single(bramRows);
        Assert.Single(tessaRows);

        // Deleting one bot's copy leaves the others intact.
        (await host.Client.DeleteAsync($"/api/bots/{one}/memories/{pippaRows[0]}")).EnsureSuccessStatusCode();
        Assert.Empty(db.Query("SELECT id FROM memories WHERE bot_id = $bot", r => r.GetGuid(0), ("$bot", one)));
        Assert.Single(db.Query("SELECT id FROM memories WHERE bot_id = $bot", r => r.GetGuid(0), ("$bot", two)));
        Assert.Single(db.Query("SELECT id FROM memories WHERE bot_id = $bot", r => r.GetGuid(0), ("$bot", three)));
    }

    // Traces to: L2-025
    [Fact]
    public void Long_transcript_splits_into_ordered_parts_within_budget_without_loss()
    {
        var lines = Enumerable.Range(1, 50).Select(i => $"Turn {i}: " + new string('a', 60)).ToList();
        var parts = TranscriptSplitter.Split(lines, 200);

        Assert.True(parts.Count > 1);
        Assert.All(parts, p => Assert.True(p.Length <= 200));
        var rejoined = string.Join('\n', parts);
        foreach (var line in lines)
        {
            Assert.Contains(line, rejoined);
        }
    }

    // Traces to: L2-060
    [Fact]
    public async Task Invalid_minutes_json_keeps_meeting_unprocessed_and_reports_error()
    {
        await using var host = await SignedInAsync();
        var one = await host.CreateBotAsync("Pippa");
        var two = await host.CreateBotAsync("Bram");
        var started = await host.Client.PostAsJsonAsync("/api/meetings", new { title = "BadJson", botIds = new[] { one, two } });
        started.EnsureSuccessStatusCode();
        var id = (await started.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        (await host.Client.PostAsJsonAsync($"/api/meetings/{id}/end", new { })).EnsureSuccessStatusCode();

        var handler = new MinutesResultHandler(host.App.Services.GetRequiredService<MeetingService>());
        var failed = new EngineRequest(Guid.NewGuid(), one, RequestPurpose.Minutes, "{}", "k", RequestState.Succeeded, null, 0, 1)
        {
            BatchId = id,
            Result = "{not valid json",
        };
        handler.Handle(failed);

        var detail = await host.Client.GetFromJsonAsync<JsonElement>($"/api/meetings/{id}");
        Assert.Equal("Processing", detail.GetProperty("state").GetString());
        Assert.False(string.IsNullOrWhiteSpace(detail.GetProperty("minutesError").GetString()));
    }
}
