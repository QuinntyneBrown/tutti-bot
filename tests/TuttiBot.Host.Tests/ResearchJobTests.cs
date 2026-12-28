using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Research;
using TuttiBot.Application.Settings;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ResearchJobTests : HostTest
{
    private const string Page = "https://shop.example/camera";
    private static readonly object Found = new
    {
        output = new
        {
            summary = "It costs 99 EUR",
            findings = new[] { new { text = "Synthetic camera, 99 EUR", url = Page, price = new { amount = 99, currency = "EUR" } } },
        },
    };

    // Traces to: L2-052, L2-051, L2-039, L2-028
    [Fact]
    public async Task A_research_prompt_holds_only_the_question_and_watch_fields()
    {
        await using var host = await SignedInAsync();
        var bot = await ReadyAsync(host);
        var item = Guid.NewGuid();
        host.App.Services.GetRequiredService<Database>().Execute(
            "INSERT INTO watch_items (id, bot_id, description, url, interval, next_check_at, target_amount, target_currency) "
            + "VALUES ($id, $bot, 'Camera @home', $url, 'daily', '2030-01-01T00:00:00Z', '90', 'EUR')",
            ("$id", item), ("$bot", bot), ("$url", Page));
        await Tutti.ScriptAsync(Research(new { question = "What does it cost?", watchItemIds = new[] { item } }), Found);

        await host.SendAsync(bot, "A private chat line about Ana");
        var results = await ResultsAsync(host, bot);

        var draft = (await Tutti.JobsAsync()).EnumerateArray().Select(job => job.GetProperty("draft"))
            .Single(job => job.GetProperty("title").GetString()!.Contains("tutti-bot research"));
        var prompt = draft.GetProperty("prompt").GetString()!;
        Assert.Equal(["agent:tutti-bot-research"], draft.GetProperty("requiredCapabilities").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal("json", draft.GetProperty("output").GetProperty("format").GetString());
        Assert.All(["What does it cost?", "Camera (at)home", Page, "90 EUR", $"{item}"], held => Assert.Contains(held, prompt));
        Assert.All(["Ana", "Scout", "synthetic prices", Tutti.Token], kept => Assert.DoesNotContain(kept, draft.GetRawText()));

        // The addresses are kept, and no message quotes the page as anyone's words.
        var result = Assert.Single(results);
        Assert.Equal("It costs 99 EUR", result.Summary);
        Assert.Equal(Page, JsonDocument.Parse(result.Findings).RootElement[0].GetProperty("url").GetString());
        Assert.Equal("research.run|Done", State(host));
        Assert.DoesNotContain(await host.TranscriptAsync(bot, _ => true), message => message.Text.Contains("99 EUR"));
    }

    // Traces to: L2-051
    [Fact]
    public async Task Without_a_recorded_containment_check_nothing_is_sent_and_the_bot_says_why()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.ScriptAsync(Research(new { question = "What does it cost?" }));

        await host.SendAsync(bot, "Find a synthetic price");
        var transcript = await host.TranscriptAsync(bot, messages => messages.Count == 2);

        Assert.Equal("Host", transcript[1].Sender);
        Assert.Contains("is not recorded in Settings", transcript[1].Text);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
        Assert.Equal("research.run|Failed", State(host));
    }

    // Traces to: L2-039
    [Fact]
    public async Task A_question_that_holds_a_stored_secret_is_not_sent()
    {
        await using var host = await SignedInAsync();
        var bot = await ReadyAsync(host);
        await Tutti.ScriptAsync(Research(new { question = $"Who made {Tutti.Token}?" }));

        await host.SendAsync(bot, "Find a synthetic price");
        await host.TranscriptAsync(bot, messages => messages.Count == 2 && messages[1].Text.Contains("stored secret"));

        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-028, L2-052
    [Fact]
    public async Task A_restart_while_the_job_runs_saves_the_result_once_and_sends_no_second_job()
    {
        Guid bot;
        await Tutti.ScriptAsync(Research(new { question = "What does it cost?" }), Found);
        await using (var first = await SignedInAsync())
        {
            bot = await ReadyAsync(first);
            await Tutti.WaitAsync(new { reason = "no-computer", message = "Busy" });
            await first.SendAsync(bot, "Find a synthetic price");
            await Tutti.WaitAsync(new { });
            await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 2);
            await Tutti.HoldAsync();
        }

        await Tutti.ReleaseAsync();
        await using var second = await SignedInAsync();
        Assert.Single(await ResultsAsync(second, bot));
        await Task.Delay(300);

        Assert.Single(await ResultsAsync(second, bot));
        Assert.Single((await Tutti.JobsAsync()).EnumerateArray(), job =>
            job.GetProperty("draft").GetProperty("title").GetString()!.Contains("tutti-bot research"));
        Assert.Equal("research.run|Done", State(second));
    }

    private static object Research(object values) =>
        new { output = new { actions = new[] { new { kind = "research.run", values, reason = "Test" } }, more = false } };

    private static async Task<Guid> ReadyAsync(RunningHost host)
    {
        host.App.Services.GetRequiredService<ISettingStore>().Set(SettingKeys.ContainmentCheck, """{"cli":"claude","on":"2026-12-28"}""");
        return await host.CreateBotAsync();
    }

    private static async Task<IReadOnlyList<ResearchResult>> ResultsAsync(RunningHost host, Guid bot)
    {
        var store = host.App.Services.GetRequiredService<IResearchStore>();
        await Poll.UntilAsync(() => store.Latest(bot, 10).Count > 0);
        return store.Latest(bot, 10);
    }

    private static string State(RunningHost host) => host.App.Services.GetRequiredService<Database>()
        .Query("SELECT kind || '|' || state FROM actions WHERE kind = 'research.run'", row => row.GetString(0)).Single();
}
