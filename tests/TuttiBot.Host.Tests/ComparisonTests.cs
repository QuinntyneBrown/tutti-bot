using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ComparisonTests : HostTest
{
    // Traces to: L2-017
    [Fact]
    public async Task A_newer_fact_updates_the_memory_and_keeps_the_old_text()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await LearnAsync(host, bot, "Ana lives in Porto", null);
        Assert.Empty(await PromptsAsync("compare"));
        var memory = Rows(host, "SELECT id FROM memories")[0];
        host.Clock.Advance(TimeSpan.FromHours(1));

        await LearnAsync(host, bot, "Ana lives in Lisbon", new { item = 1, decision = "replace", memoryId = memory });

        Assert.Equal([memory + "|Ana lives in Lisbon"], Rows(host, "SELECT id || '|' || text FROM memories WHERE updated_at > created_at"));
        Assert.Equal(["Ana lives in Porto"], Rows(host, "SELECT text FROM memory_versions"));
        Assert.Equal(["2"], Rows(host, "SELECT CAST(COUNT(*) AS TEXT) FROM memory_sources"));
        var prompt = Assert.Single(await PromptsAsync("compare"));
        Assert.All(["Ana lives in Porto", "Ana lives in Lisbon", memory], held => Assert.Contains(held, prompt));
        Assert.Equal([""], Rows(host, "SELECT DISTINCT body || COALESCE(result, '') FROM engine_requests"));
    }

    // Traces to: L2-017
    [Theory]
    [InlineData("add", 2)]
    [InlineData("ignore", 1)]
    public async Task A_near_item_is_added_or_ignored_as_decided(string decision, int memories)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await LearnAsync(host, bot, "Ana lives in Porto", null);

        await LearnAsync(host, bot, "Ana lives with Rui", new { item = 1, decision });

        Assert.Equal(memories, Rows(host, "SELECT id FROM memories").Count);
        Assert.Contains("Ana lives in Porto", Rows(host, "SELECT text FROM memories"));
    }

    // Traces to: L2-017, L2-020
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_memory_that_was_not_offered_is_never_replaced(bool ofAnotherBot)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var other = await host.CreateBotAsync("Finch");
        await LearnAsync(host, bot, "Ana lives in Porto", null);
        await LearnAsync(host, other, "Ana lives in Faro", null);
        var named = ofAnotherBot ? Rows(host, "SELECT id FROM memories WHERE text LIKE '%Faro'")[0] : $"{Guid.NewGuid()}";

        await LearnAsync(host, bot, "Ana lives in Lisbon", new { item = 1, decision = "replace", memoryId = named });

        Assert.Equal(["Ana lives in Porto", "Ana lives in Faro"], Rows(host, "SELECT text FROM memories ORDER BY rowid"));
        Assert.DoesNotContain("Faro", Assert.Single(await PromptsAsync("compare")));
    }

    // Traces to: L2-017
    [Theory]
    [InlineData("Owner", 1, true)]
    [InlineData("Owner", -1, false)]
    [InlineData("Bot", 1, false)]
    public async Task What_the_owner_corrected_gives_way_only_to_their_later_words(string sender, int hoursLater, bool replaced)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await LearnAsync(host, bot, "Ana lives in Porto", null);
        var memory = Rows(host, "SELECT id FROM memories")[0];
        Database(host).Execute(
            "UPDATE memories SET owner_corrected = 1, text = 'Ana lives in Braga', updated_at = $at",
            ("$at", host.Clock.GetUtcNow() - TimeSpan.FromHours(hoursLater)));

        await LearnAsync(host, bot, "Ana lives in Lisbon", new { item = 1, decision = "replace", memoryId = memory }, sender);

        Assert.Equal([replaced ? "Ana lives in Lisbon" : "Ana lives in Braga"], Rows(host, "SELECT text FROM memories"));
        Assert.Equal(replaced ? 1 : 0, Rows(host, "SELECT text FROM memory_versions").Count);
    }

    // Traces to: L2-017, L2-010
    [Fact]
    public async Task A_failed_comparison_is_asked_again_and_a_result_is_applied_once()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await LearnAsync(host, bot, "Ana lives in Porto", null);
        await StartLearningAsync(host, bot, "Ana lives with Rui", "Owner", new { nonsense = true });
        await Tutti.ScriptAsync(new { output = new { nonsense = true } });
        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM extraction_batches WHERE attempts = 2") is ["Comparing"]);
        Assert.Single(Rows(host, "SELECT id FROM memories"));

        await Tutti.ScriptAsync(new { output = new { decisions = new[] { new { item = 1, decision = "add" } } } });
        host.Clock.Advance(TimeSpan.FromMinutes(11));
        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM memories").Count == 2);

        // As if a stop had come before the end was noted.
        Database(host).Execute("UPDATE engine_requests SET handled_at = NULL WHERE purpose = 'Compare' AND state = 'Succeeded'");
        host.Clock.Advance(TimeSpan.FromMinutes(1));
        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM engine_requests WHERE handled_at IS NULL").Count == 0);
        Assert.Equal(2, Rows(host, "SELECT id FROM memories").Count);
    }

    /// <summary>Has the bot find <paramref name="fact"/> in a new message and waits until it is dealt with.</summary>
    private async Task LearnAsync(RunningHost host, Guid bot, string fact, object? decision, string sender = "Owner")
    {
        await StartLearningAsync(host, bot, fact, sender, decision is null ? null : new { decisions = new[] { decision } });
        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM extraction_batches").TrueForAll(state => state == "Succeeded")
            && Rows(host, "SELECT id FROM messages WHERE extracted = 0").Count == 0);
    }

    private async Task StartLearningAsync(RunningHost host, Guid bot, string fact, string sender, object? comparison)
    {
        var id = Guid.NewGuid();
        var item = new { type = "fact", text = fact, sourceMessageIds = new[] { id } };
        await Tutti.ScriptAsync(comparison is null
            ? [new { output = new { items = new[] { item } } }]
            : [new { output = new { items = new[] { item } } }, new { output = comparison }]);
        var database = Database(host);
        database.Execute(
            "INSERT INTO conversations (id, bot_id, quiet_since) VALUES ($id, $bot, $long) "
            + "ON CONFLICT (bot_id) WHERE meeting_id IS NULL DO UPDATE SET quiet_since = $long",
            ("$id", Guid.NewGuid()), ("$bot", bot), ("$long", DateTimeOffset.UnixEpoch));
        database.Execute(
            "INSERT INTO messages (id, conversation_id, bot_id, sender, channel, text, at) "
            + "SELECT $id, id, bot_id, $sender, 'Ui', $text, $at FROM conversations WHERE bot_id = $bot",
            ("$id", id), ("$bot", bot), ("$sender", sender), ("$text", fact), ("$at", host.Clock.GetUtcNow()));
        host.Clock.Advance(TimeSpan.FromSeconds(31));
    }

    private async Task<List<string>> PromptsAsync(string purpose) => [.. (await Tutti.JobsAsync()).EnumerateArray()
        .Select(job => job.GetProperty("draft"))
        .Where(draft => draft.GetProperty("title").GetString()!.Contains(purpose, StringComparison.Ordinal))
        .Select(draft => draft.GetProperty("prompt").GetString()!)];

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private static List<string> Rows(RunningHost host, string sql) => Database(host).Query(sql, row => row.GetString(0));
}
