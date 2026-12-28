using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class LimitsTests : HostTest
{
    private static readonly Limits Valid = new(8, 200, 5, 30, 10);

    // Traces to: L2-011, L2-012
    [Theory]
    [InlineData("stepsPerWakeUp", 0.0, "Enter a number from 1 to 20.")]
    [InlineData("stepsPerWakeUp", 21.0, "Enter a number from 1 to 20.")]
    [InlineData("stepsPerWakeUp", 2.5, "Enter a number from 1 to 20.")]
    [InlineData("stepsPerWakeUp", null, "Enter a number from 1 to 20.")]
    [InlineData("dailyCalls", -1.0, "Enter a number from 0 to 2,000.")]
    [InlineData("dailyCalls", 2001.0, "Enter a number from 0 to 2,000.")]
    [InlineData("heartbeatMinutes", 61.0, "Enter a number from 1 to 60.")]
    [InlineData("runningStallMinutes", 4.0, "Enter a number from 5 to 240.")]
    [InlineData("queuedStallMinutes", 1e300, "Enter a number from 1 to 240.")]
    public async Task A_step_limit_outside_1_to_20_is_refused(string field, double? value, string why)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var edit = JsonSerializer.SerializeToNode(Valid with { DailyCalls = 7 }, JsonSerializerOptions.Web)!;
        edit[field] = value;

        using var answer = await host.Client.PutAsJsonAsync($"/api/bots/{bot}/limits", edit);

        Assert.Equal(HttpStatusCode.BadRequest, answer.StatusCode);
        var errors = (await answer.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.Equal(why, Assert.Single(errors.EnumerateObject(), error => error.Name == field).Value[0].GetString());
        Assert.Equal(200, (await ReadAsync(host, bot)).GetProperty("dailyCalls").GetInt32());
    }

    // Traces to: L2-011, L2-012
    [Fact]
    public async Task Saved_limits_hold_for_the_next_wake_up_and_after_a_restart()
    {
        Guid bot;
        await using (var first = await SignedInAsync())
        {
            bot = await first.CreateBotAsync();
            await SaveAsync(first, bot, new(1, 2, 7, 60, 20));
        }

        await using var host = await SignedInAsync();
        var limits = await ReadAsync(host, bot);
        Assert.Equal(new Limits(1, 2, 7, 60, 20), limits.Deserialize<Limits>(JsonSerializerOptions.Web));
        Assert.Equal(0, limits.GetProperty("used").GetInt32());

        var more = new { output = new { actions = Array.Empty<object>(), more = true } };
        await Tutti.ScriptAsync(more, more);
        await host.SendAsync(bot, "First");
        await host.TranscriptAsync(bot, messages => messages.Any(message => message.Text == "I stopped here: the step limit was reached."));
        await host.SendAsync(bot, "Second");
        await Poll.UntilAsync(async () => (await ReadAsync(host, bot)).GetProperty("reachedAt").ValueKind == JsonValueKind.String);
        await host.SendAsync(bot, "Third");
        await Poll.UntilAsync(async () => (await ReadAsync(host, bot)).GetProperty("held").GetInt32() == 1);

        Assert.Equal(2, (await Tutti.JobsAsync()).GetArrayLength());
        Assert.InRange(
            host.Clock.GetUtcNow() - (await ReadAsync(host, bot)).GetProperty("reachedAt").GetDateTimeOffset(), TimeSpan.Zero, TimeSpan.FromMinutes(1));
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.GetAsync($"/api/bots/{Guid.NewGuid()}/limits")).StatusCode);
    }

    // Traces to: L2-037
    [Fact]
    public async Task A_request_lives_as_long_as_the_saved_lifetime_from_1_to_168_hours()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        foreach (var hours in new double?[] { 0, 169, 1.5, null })
        {
            using var refused = await host.Client.PutAsJsonAsync("/api/settings/approval-lifetime", new { hours });
            Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        }

        Assert.Equal(24, (await host.Client.GetFromJsonAsync<JsonElement>("/api/settings/approval-lifetime")).GetProperty("hours").GetInt32());
        (await host.Client.PutAsJsonAsync("/api/settings/approval-lifetime", new { hours = 168 })).EnsureSuccessStatusCode();
        await Tutti.ScriptAsync(new { output = new { actions = new[] { new { kind = "email.send", values = Email, reason = "Test" } }, more = false } });

        await host.SendAsync(bot, "Send it");

        JsonElement waiting = default;
        await Poll.UntilAsync(async () => (waiting = await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).GetArrayLength() == 1);
        Assert.InRange(
            waiting[0].GetProperty("expiresAt").GetDateTimeOffset() - host.Clock.GetUtcNow(), TimeSpan.FromHours(167), TimeSpan.FromHours(168));
    }

    private static object Email => new { to = "broker@example.com", subject = "Synthetic", body = "Nothing real" };

    private static async Task SaveAsync(RunningHost host, Guid bot, Limits limits) =>
        (await host.Client.PutAsJsonAsync($"/api/bots/{bot}/limits", limits)).EnsureSuccessStatusCode();

    private static Task<JsonElement> ReadAsync(RunningHost host, Guid bot) =>
        host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/limits");

    private sealed record Limits(int StepsPerWakeUp, int DailyCalls, int HeartbeatMinutes, int RunningStallMinutes, int QueuedStallMinutes);
}
