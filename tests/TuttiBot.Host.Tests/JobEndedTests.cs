using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Settings;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class JobEndedTests : HostTest
{
    private const string Question = "What does it cost?";

    private static readonly object Ask = new
    {
        output = new { actions = new[] { new { kind = "research.run", values = new { question = Question }, reason = "Test" } }, more = false },
    };

    private static readonly object Found = new { output = new { summary = "It costs 99 EUR", findings = Array.Empty<object>() } };

    // Traces to: L2-005, L2-014
    [Fact]
    public async Task An_ended_job_is_one_change_and_the_reply_lands_in_its_chat()
    {
        await using var host = await SignedInAsync();
        var bot = await ReadyAsync(host);
        await Tutti.ScriptAsync(Ask, Found, Reply("It costs 99 EUR."));

        await host.SendAsync(bot, "Find a synthetic price");

        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 2);
        Assert.Equal(("Bot", "It costs 99 EUR."), transcript[1]);
        var prompt = (await PromptsAsync())[^1];
        Assert.Contains("Its status is Succeeded.", prompt);
        Assert.Contains($"Job: Research: {Question}\nIt costs 99 EUR", prompt);
        // What the web said is data, so the reply that repeats it is marked.
        var page = await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/messages");
        Assert.True(page.GetProperty("items")[1].GetProperty("untrusted").GetBoolean());
        var latest = await host.Client.GetFromJsonAsync<JsonElement>("/api/replies/latest");
        Assert.Equal($"Research: {Question}", latest.GetProperty("job").GetProperty("title").GetString());

        // Neither the heartbeat nor the end of the thinking jobs reports anything more.
        host.Clock.Advance(TimeSpan.FromMinutes(5));
        await Task.Delay(300);
        Assert.Equal(3, (await Tutti.JobsAsync()).GetArrayLength());
        Assert.Equal(["Message", "Event"], Origins(host));
    }

    // Traces to: L2-005
    [Theory]
    [InlineData("Failed")]
    [InlineData("Cancelled")]
    public async Task A_job_that_did_not_succeed_is_reported_with_what_Tutti_says(string status)
    {
        await using var host = await SignedInAsync();
        var bot = await ReadyAsync(host);
        await Tutti.ScriptAsync(Ask, new { status, summary = "The page did not load" }, Reply("No result."));

        await host.SendAsync(bot, "Find a synthetic price");

        Assert.Equal("No result.", (await host.TranscriptAsync(bot, messages => messages.Count == 2))[1].Text);
        var prompt = (await PromptsAsync())[^1];
        Assert.Contains($"Its status is {status}.", prompt);
        Assert.Contains("The page did not load", prompt);
    }

    // Traces to: L2-005, L2-061
    [Fact]
    [FailureRow("Host restarts")]
    public async Task A_job_that_ended_while_the_host_was_stopped_is_reported_once()
    {
        Guid bot;
        await Tutti.HoldAsync("tutti-bot research");
        await Tutti.ScriptAsync(Ask, Found, Reply("It costs 99 EUR."));
        await using (var first = await SignedInAsync())
        {
            bot = await ReadyAsync(first);
            await first.SendAsync(bot, "Find a synthetic price");
            await Poll.UntilAsync(() => State(first) == "Accepted");
        }

        await Tutti.ReleaseAsync();
        await using (var second = await SignedInAsync())
        {
            await second.TranscriptAsync(bot, messages => messages.Count == 2);
        }

        await using var third = await SignedInAsync();
        await Task.Delay(300);
        Assert.Equal(2, (await third.TranscriptAsync(bot, _ => true)).Count);
        Assert.Equal(3, (await Tutti.JobsAsync()).GetArrayLength());
    }

    private static object Reply(string text) => new
    {
        output = new { actions = new[] { new { kind = "message.owner", values = new { text }, reason = "Test" } }, more = false },
    };

    private static async Task<Guid> ReadyAsync(RunningHost host)
    {
        host.App.Services.GetRequiredService<ISettingStore>().Set(SettingKeys.ContainmentCheck, """{"cli":"claude","on":"2026-12-28"}""");
        return await host.CreateBotAsync();
    }

    private static string? State(RunningHost host) => host.App.Services.GetRequiredService<Database>()
        .Query("SELECT state FROM engine_requests WHERE purpose = 'Research'", row => row.GetString(0)).SingleOrDefault();

    private static List<string> Origins(RunningHost host) => host.App.Services.GetRequiredService<Database>()
        .Query("SELECT origin FROM wake_ups ORDER BY rowid", row => row.GetString(0));

    private async Task<string[]> PromptsAsync() => [.. (await Tutti.JobsAsync()).EnumerateArray()
        .Select(job => job.GetProperty("draft").GetProperty("prompt").GetString()!)];
}
