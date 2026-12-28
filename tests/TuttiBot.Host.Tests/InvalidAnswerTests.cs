using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class InvalidAnswerTests : HostTest
{
    private const string ToldOfThinking = "I couldn’t get a usable answer for that. The job in Tutti shows why.";
    private const string ToldOfReading =
        "I couldn’t learn from our last messages: the model’s reply didn’t match the expected form twice. I’ll read them again later.";
    private const string ToldOfComparing =
        "I couldn’t save what I learned: the model’s reply didn’t match the expected form twice. I’ll try again later.";

    private static readonly object Nonsense = new { output = new { nonsense = true } };
    private static readonly object Mismatch = new { status = "Failed", summary = "The output does not match the schema" };

    // Traces to: L2-060, L2-010, L2-072
    [Theory]
    [FailureRow("Model returns invalid JSON")]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_second_unusable_answer_tells_the_owner_and_no_third_job_is_sent(bool foundByTutti)
    {
        var bad = foundByTutti ? Mismatch : Nonsense;
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.ScriptAsync(bad, bad);
        await host.SendAsync(bot, "I take my tea without sugar");
        await Poll.UntilAsync(() => Said(host).SequenceEqual([ToldOfThinking]));
        Assert.Empty(Rows(host, "SELECT id FROM actions"));

        await Tutti.ScriptAsync(bad, bad);
        host.Clock.Advance(TimeSpan.FromMinutes(11));
        await Poll.UntilAsync(() => Said(host).SequenceEqual([ToldOfThinking, ToldOfReading]));
        await Task.Delay(300);

        var jobs = (await Tutti.JobsAsync()).EnumerateArray().Select(job => job.GetProperty("draft")).ToList();
        Assert.Equal(4, jobs.Count);
        Assert.Equal(4, jobs.Select(draft => draft.GetProperty("dedupKey").GetString()).Distinct().Count());
        Assert.Equal(jobs[2].GetProperty("prompt").GetString(), jobs[3].GetProperty("prompt").GetString());
        Assert.Equal(["Think|1|", "Think|2|1", "Extract|1|", "Extract|2|1"], Rows(host,
            "SELECT purpose || '|' || attempt || '|' || COALESCE(retry_of IS NOT NULL, '') FROM engine_requests ORDER BY rowid")
            .ConvertAll(row => row.EndsWith("|0", StringComparison.Ordinal) ? row[..^1] : row));
        Assert.Equal(["4"], Rows(host, "SELECT used FROM call_counts"));
        Assert.Contains("0", Rows(host, "SELECT extracted FROM messages WHERE sender = 'Owner'"));
        Assert.Empty(Rows(host, "SELECT id FROM memories"));
    }

    // Traces to: L2-060
    [Fact]
    public async Task One_retry_that_succeeds_is_used_and_nobody_is_told()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await LearnAsync(host, bot, "Ana lives in Porto");

        await LearnAsync(host, bot, "Ana lives with Rui", Nonsense, Decided("add"));

        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM memories").Count == 2);
        Assert.Equal(2, Rows(host, "SELECT id FROM engine_requests WHERE purpose = 'Compare'").Count);
        Assert.Empty(Said(host));
    }

    // Traces to: L2-060
    [Fact]
    public async Task What_was_found_is_kept_when_it_could_not_be_compared()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await LearnAsync(host, bot, "Ana lives in Porto");

        await LearnAsync(host, bot, "Ana lives with Rui", Mismatch, Mismatch);

        await Poll.UntilAsync(() => Said(host).SequenceEqual([ToldOfComparing]));
        Assert.Equal(["Ana lives with Rui"], Rows(host, "SELECT text FROM compared_items"));
        // It is asked again later, and the owner is not told each time.
        await Tutti.ScriptAsync(Mismatch, Mismatch, Decided("add"));
        await Poll.UntilAsync(() =>
        {
            host.Clock.Advance(TimeSpan.FromMinutes(5));
            return Rows(host, "SELECT id FROM memories").Count == 2;
        });
        Assert.Single(Said(host));
    }

    // Traces to: L2-060
    [Theory]
    [InlineData("Think")]
    [InlineData("Extract")]
    public async Task A_restart_between_the_two_sends_no_third_job(string purpose)
    {
        // The retry is saved, and the host stops before it is sent.
        await using (var first = await SignedInAsync(new ThrowingCrashPoint("before-job-sent", everyTime: true, after: purpose == "Think" ? 1 : 2)))
        {
            var bot = await first.CreateBotAsync();
            if (purpose == "Extract")
            {
                await Tutti.ScriptAsync(new { output = new { actions = Array.Empty<object>(), more = false } });
                await first.SendAsync(bot, "I take my tea without sugar");
                await Poll.UntilAsync(() => Rows(first, "SELECT state FROM wake_ups") is ["Done"]);
            }

            await Tutti.ScriptAsync(Nonsense, Nonsense);
            await (purpose == "Think" ? first.SendAsync(bot, "Hello") : Task.CompletedTask);
            first.Clock.Advance(TimeSpan.FromMinutes(11));
            await Poll.UntilAsync(() => Asked(first, purpose) == 2);
            Assert.Empty(Said(first));
        }

        await using var host = await SignedInAsync();
        await Poll.UntilAsync(() => Said(host).Count == 1);
        await Task.Delay(300);
        Assert.Equal(2, Asked(host, purpose));
    }

    private static object Decided(string decision) => new { output = new { decisions = new[] { new { item = 1, decision } } } };

    private static int Asked(RunningHost host, string purpose) =>
        Rows(host, $"SELECT id FROM engine_requests WHERE purpose = '{purpose}'").Count;

    /// <summary>Has the bot find <paramref name="fact"/> in a new message; the answers are those of the comparison.</summary>
    private async Task LearnAsync(RunningHost host, Guid bot, string fact, params object[] comparison)
    {
        var id = Guid.NewGuid();
        await Tutti.ScriptAsync(
        [
            new { output = new { items = new[] { new { type = "fact", text = fact, sourceMessageIds = new[] { id } } } } },
            .. comparison,
        ]);
        var database = host.App.Services.GetRequiredService<Database>();
        database.Execute(
            "INSERT INTO conversations (id, bot_id, quiet_since) VALUES ($id, $bot, $long) "
            + "ON CONFLICT (bot_id) WHERE meeting_id IS NULL DO UPDATE SET quiet_since = $long",
            ("$id", Guid.NewGuid()), ("$bot", bot), ("$long", DateTimeOffset.UnixEpoch));
        database.Execute(
            "INSERT INTO messages (id, conversation_id, bot_id, sender, channel, text, at) "
            + "SELECT $id, id, bot_id, 'Owner', 'Ui', $text, $at FROM conversations WHERE bot_id = $bot",
            ("$id", id), ("$bot", bot), ("$text", fact), ("$at", host.Clock.GetUtcNow()));
        host.Clock.Advance(TimeSpan.FromSeconds(31));
        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM messages WHERE extracted = 0 AND sender = 'Owner'").Count == 0);
    }

    private static List<string> Said(RunningHost host) => Rows(host, "SELECT text FROM messages WHERE sender = 'Host' ORDER BY rowid");

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
