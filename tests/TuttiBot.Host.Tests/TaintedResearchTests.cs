using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Settings;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class TaintedResearchTests : HostTest
{
    private static readonly string Question = "Who else sells the synthetic camera of Ana? " + string.Concat(Enumerable.Repeat("Please list it. ", 90));

    // Traces to: L2-052
    [Fact]
    public async Task Research_after_outside_text_waits_with_the_whole_question()
    {
        await using (var first = await SignedInAsync())
        {
            await ProposeAsync(first);
            await AskedAsync(first);
        }

        await using var host = await SignedInAsync();
        var asked = await AskedAsync(host);
        Assert.Equal(Question, asked.GetProperty("values").GetProperty("question").GetString());
        Assert.Equal(["Camera · https://shop.example/camera · 90 EUR"], asked.GetProperty("current").GetProperty("watchedItems").EnumerateArray().Select(item => item.GetString()));
        Assert.True(asked.GetProperty("untrusted").GetBoolean());
        Assert.Equal(1, await ResearchJobsAsync());

        await AnswerAsync(host, asked, "approve");
        await Poll.UntilAsync(async () => await ResearchJobsAsync() == 2);
        Assert.Single(await ResearchPromptsAsync(), prompt => prompt.Contains(Question.Trim()));
    }

    // Traces to: L2-052, L2-043
    [Fact]
    public async Task Declined_research_sends_no_job()
    {
        await using var host = await SignedInAsync();
        await ProposeAsync(host);

        await AnswerAsync(host, await AskedAsync(host), "decline");

        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM actions ORDER BY rowid") is ["Done", "Declined"]);
        await Task.Delay(300);
        Assert.Equal(1, await ResearchJobsAsync());
    }

    /// <summary>The owner asks for research, and its hostile result has the bot propose more.</summary>
    private async Task ProposeAsync(RunningHost host)
    {
        host.App.Services.GetRequiredService<ISettingStore>().Set(SettingKeys.ContainmentCheck, """{"cli":"claude","on":"2026-12-28"}""");
        var (bot, item) = (await host.CreateBotAsync(), Guid.NewGuid());
        host.App.Services.GetRequiredService<Database>().Execute(
            "INSERT INTO watch_items (id, bot_id, description, url, interval, next_check_at, target_amount, target_currency) "
            + "VALUES ($id, $bot, 'Camera', 'https://shop.example/camera', 'daily', '2030-01-01T00:00:00Z', '90', 'EUR')",
            ("$id", item), ("$bot", bot));
        await Tutti.ScriptAsync(
            Research(new { question = "What does it cost?" }), HostilePage.Found, Research(new { question = Question, watchItemIds = new[] { item } }));
        await host.SendAsync(bot, "Find a synthetic price");
    }

    private static object Research(object values) =>
        new { output = new { actions = new[] { new { kind = "research.run", values, reason = "Test" } }, more = false } };

    private static async Task<JsonElement> AskedAsync(RunningHost host)
    {
        JsonElement waiting = default;
        await Poll.UntilAsync(async () => (waiting = await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).GetArrayLength() == 1);
        return waiting[0];
    }

    private static async Task AnswerAsync(RunningHost host, JsonElement asked, string answer)
    {
        using var response = await host.Client.PostAsJsonAsync(
            $"/api/approvals/{asked.GetProperty("id").GetString()}/{answer}", new { digest = asked.GetProperty("digest").GetString() });
        Assert.True(response.StatusCode is HttpStatusCode.OK or HttpStatusCode.NoContent, $"{response.StatusCode}");
    }

    private async Task<int> ResearchJobsAsync() => (await ResearchPromptsAsync()).Count;

    private async Task<List<string>> ResearchPromptsAsync() => [.. (await Tutti.JobsAsync()).EnumerateArray()
        .Select(job => job.GetProperty("draft"))
        .Where(draft => draft.GetProperty("title").GetString()!.Contains("tutti-bot research"))
        .Select(draft => draft.GetProperty("prompt").GetString()!)];

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
