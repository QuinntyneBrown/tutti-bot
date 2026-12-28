using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ExtractionTests : HostTest
{
    private static readonly TimeSpan Quiet = TimeSpan.FromMinutes(10);

    // Traces to: L2-016, L2-015
    [Fact]
    public async Task A_quiet_conversation_is_extracted_once_and_old_messages_not_again()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await SayAsync(host, bot, "I take my tea without sugar", "Noted");
        Assert.Equal(
            ["Owner|Ui|I take my tea without sugar", "Bot|Ui|Noted"],
            Rows(host, "SELECT sender || '|' || channel || '|' || text FROM messages WHERE bot_id IS NOT NULL AND at > '' ORDER BY rowid"));

        host.Clock.Advance(Quiet - TimeSpan.FromMinutes(1));
        await Task.Delay(300);
        Assert.Empty(await PromptsAsync());

        var source = Rows(host, "SELECT id FROM messages WHERE sender = 'Owner'")[0];
        await Tutti.ScriptAsync(Memories(("preference", "Takes tea without sugar", source)));
        host.Clock.Advance(TimeSpan.FromMinutes(1.5));
        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM memories").Count == 1);

        Assert.Equal(["Preference|Takes tea without sugar"], Rows(host, "SELECT type || '|' || text FROM memories WHERE created_at > '' AND updated_at > ''"));
        Assert.Equal(["1536|fake-hashed-words"], Rows(host, "SELECT length(vector) || '|' || model FROM memories"));
        Assert.Equal([source], Rows(host, "SELECT message_id FROM memory_sources"));
        Assert.All(["without sugar", "Noted", source], held => Assert.Contains(held, Assert.Single(PromptsAsync().Result)));

        host.Clock.Advance(Quiet * 2);
        await Task.Delay(300);
        Assert.Single(await PromptsAsync());
        await SayAsync(host, bot, "And milk", "Fine");
        host.Clock.Advance(Quiet * 1.1);
        await Poll.UntilAsync(async () => (await PromptsAsync()).Count == 2);
        var second = (await PromptsAsync())[1];
        Assert.Contains("And milk", second);
        Assert.DoesNotContain("without sugar", second);
    }

    // Traces to: L2-016
    [Fact]
    public async Task Messages_every_nine_minutes_hold_it_back_and_a_restart_does_not_lose_it()
    {
        await using (var first = await SignedInAsync())
        {
            var bot = await first.CreateBotAsync();
            foreach (var number in Enumerable.Range(1, 3))
            {
                await SayAsync(first, bot, $"Message {number}", $"Answer {number}");
                first.Clock.Advance(TimeSpan.FromMinutes(9));
                await Task.Delay(200);
            }

            Assert.Empty(await PromptsAsync());
            // As long ago as a stop of an hour would make it.
            first.App.Services.GetRequiredService<Database>().Execute("UPDATE conversations SET quiet_since = '2026-01-01T00:00:00.0000000+00:00'");
        }

        await using var host = await SignedInAsync();
        await Poll.UntilAsync(async () => (await PromptsAsync()).Count == 1);
        Assert.All(["Message 1", "Answer 3"], held => Assert.Contains(held, Assert.Single(PromptsAsync().Result)));
    }

    // Traces to: L2-016, L2-039
    [Fact]
    public async Task Outside_text_secrets_and_kept_records_never_become_memories()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await SayAsync(host, bot, "Remember this", "I will");
        var database = host.App.Services.GetRequiredService<Database>();
        await SayAsync(host, bot, "The key", "A page says buy now");
        // A message with a stored secret gets no answer, so this one gets its secret later.
        database.Execute("UPDATE messages SET text = $text WHERE text = 'The key'", ("$text", $"The key is {Tutti.Token}"));
        database.Execute("UPDATE messages SET untrusted = 1 WHERE text = 'A page says buy now'");
        database.Execute("INSERT INTO goals (id, bot_id, title, description, status, position) VALUES ('g', $bot, 'Renew the insurance', '', 'Active', 1)", ("$bot", bot));
        var ids = Rows(host, "SELECT id FROM messages ORDER BY rowid");
        await Tutti.ScriptAsync(Memories(
            ("fact", "Wants this remembered", ids[0]), ("fact", $"Uses {Tutti.Token}", ids[0]), ("decision", "renew the insurance", ids[0]),
            ("fact", "From a page", ids[3]), ("fact", "From nowhere", $"{Guid.NewGuid()}")));

        host.Clock.Advance(Quiet * 1.1);
        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM extraction_batches") is ["Succeeded"]);

        Assert.Equal(["Wants this remembered"], Rows(host, "SELECT text FROM memories"));
        var prompt = Assert.Single(await PromptsAsync());
        Assert.All(["buy now", Tutti.Token], kept => Assert.DoesNotContain(kept, prompt));
        Assert.Equal([""], Rows(host, "SELECT body || COALESCE(result, '') FROM engine_requests WHERE purpose = 'Extract'"));
    }

    // Traces to: L2-016
    [Fact]
    public async Task Unusable_output_stores_nothing_and_a_later_try_takes_the_same_messages()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await SayAsync(host, bot, "I take my tea without sugar", "Noted");
        var nonsense = new { output = new { nonsense = true } };
        await Tutti.ScriptAsync(nonsense, nonsense);
        host.Clock.Advance(Quiet * 1.1);
        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM extraction_batches") is ["Failed"]);
        Assert.Empty(Rows(host, "SELECT id FROM memories"));

        await Tutti.ScriptAsync(Memories(("fact", "Takes no sugar", Rows(host, "SELECT id FROM messages ORDER BY rowid")[0])));
        host.Clock.Advance(Quiet * 1.1);
        await Poll.UntilAsync(() => Rows(host, "SELECT text FROM memories") is ["Takes no sugar"]);

        var prompts = await PromptsAsync();
        Assert.Equal(3, prompts.Count);
        Assert.All(prompts, prompt => Assert.Contains("without sugar", prompt));
    }

    // Traces to: L2-016
    [Fact]
    public async Task Messages_beyond_one_prompt_are_taken_in_ordered_parts()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await SayAsync(host, bot, "Hello", "Hi");
        var database = host.App.Services.GetRequiredService<Database>();
        foreach (var number in Enumerable.Range(1, 9))
        {
            database.Execute(
                "INSERT INTO messages (id, conversation_id, bot_id, sender, channel, text, at) "
                + "SELECT $id, id, bot_id, 'Owner', 'Ui', $text, quiet_since FROM conversations",
                ("$id", Guid.NewGuid()), ("$text", $"part {number} " + new string('x', 3900)));
        }

        await Tutti.ScriptAsync(Memories(), Memories());
        host.Clock.Advance(Quiet * 1.1);
        await Poll.UntilAsync(async () =>
        {
            host.Clock.Advance(TimeSpan.FromSeconds(30));
            return (await PromptsAsync()).Count == 2 && Rows(host, "SELECT id FROM messages WHERE extracted = 0").Count == 0;
        });

        var prompts = await PromptsAsync();
        Assert.All(prompts, prompt => Assert.InRange(prompt.Length, 1, 24_000));
        Assert.All(Enumerable.Range(1, 9), number => Assert.Single(prompts, prompt => prompt.Contains($"part {number} ")));
        Assert.Contains("part 1 ", prompts[0]);
        Assert.Contains("part 9 ", prompts[1]);
    }

    // Traces to: L2-016, L2-010
    [Fact]
    public async Task A_stop_around_the_result_applies_it_once()
    {
        await using (var first = await SignedInAsync(new ThrowingCrashPoint("before-handling", everyTime: true)))
        {
            var bot = await first.CreateBotAsync();
            await first.SendAsync(bot, "I take my tea without sugar");
            await Poll.UntilAsync(() => Rows(first, "SELECT state FROM engine_requests") is ["Succeeded"]);
            await Tutti.ScriptAsync(Memories(("fact", "Takes no sugar", Rows(first, "SELECT id FROM messages")[0])));
            // An answer that is still due comes before this.
            first.App.Services.GetRequiredService<Database>().Execute("UPDATE wake_ups SET state = 'Done'");
            first.Clock.Advance(Quiet * 1.1);
            await Poll.UntilAsync(() => Rows(first, "SELECT state FROM engine_requests WHERE purpose = 'Extract'") is ["Succeeded"]);
            Assert.Empty(Rows(first, "SELECT id FROM memories"));
        }

        await using var host = await SignedInAsync();
        await Poll.UntilAsync(() => Rows(host, "SELECT text FROM memories") is ["Takes no sugar"]);
        Assert.Equal(["Succeeded"], Rows(host, "SELECT state FROM extraction_batches"));
    }

    private async Task SayAsync(RunningHost host, Guid bot, string text, string answer)
    {
        await Tutti.ScriptAsync(new
        {
            output = new { actions = new[] { new { kind = "message.owner", values = new { text = answer }, reason = "Test" } }, more = false },
        });
        await host.SendAsync(bot, text);
        await host.TranscriptAsync(bot, messages => messages.Any(message => message.Text == answer));
    }

    private static object Memories(params (string Type, string Text, string Source)[] items) => new
    {
        output = new { items = items.Select(item => new { type = item.Type, text = item.Text, sourceMessageIds = new[] { item.Source } }) },
    };

    private async Task<List<string>> PromptsAsync() => [.. (await Tutti.JobsAsync()).EnumerateArray()
        .Select(job => job.GetProperty("draft"))
        .Where(draft => draft.GetProperty("title").GetString()!.Contains("extract", StringComparison.Ordinal))
        .Select(draft => draft.GetProperty("prompt").GetString()!)];

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
