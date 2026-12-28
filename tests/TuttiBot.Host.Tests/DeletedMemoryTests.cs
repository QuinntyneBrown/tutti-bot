using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Memory;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class DeletedMemoryTests : HostTest
{
    private const string Said = "By the way, the car stays at the harbour";
    private const string Known = "Ana parks the car at the harbour garage";

    // Traces to: L2-022, L2-072
    [Fact]
    [KeyTest]
    public async Task A_deleted_memory_is_not_recalled()
    {
        Guid bot, memory;
        await using (var host = await SignedInAsync())
        {
            bot = await host.CreateBotAsync();
            memory = Remember(host, bot, Known, Say(host, bot, Said));
            var before = await AskAsync(host, bot, "Where does Ana park the car?");
            Assert.Contains(Known, before);
            Assert.Contains(Said, before);
            await SettledAsync(host);

            Assert.Equal(HttpStatusCode.NoContent, await DeleteAsync(host, bot, memory));

            var after = await AskAsync(host, bot, "And where does Ana park the car today?");
            Assert.DoesNotContain("harbour", after);
            await SettledAsync(host);
            Assert.All(["tutti-bot.db", "tutti-bot.db-wal"], file => Assert.DoesNotContain(Known, Bytes(file)));
            Assert.Contains(Said, Bytes("tutti-bot.db"));
        }

        await using var again = await SignedInAsync();
        Assert.DoesNotContain("harbour", await AskAsync(again, bot, "Tell me where Ana parks the car"));
        Assert.Equal(HttpStatusCode.NotFound, await DeleteAsync(again, bot, memory));
    }

    // Traces to: L2-022
    [Fact]
    public async Task What_a_running_comparison_found_in_the_same_message_is_not_kept()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var old = Remember(host, bot, "Rui drinks synthetic coffee", null);
        var said = Say(host, bot, Said);
        await Tutti.ScriptAsync(new
        {
            output = new
            {
                items = new[]
                {
                    new { type = "fact", text = "Harbour garage holds nothing else", sourceMessageIds = new[] { said } },
                    new { type = "fact", text = "Rui drinks harbour coffee", sourceMessageIds = new[] { said } },
                },
            },
        });
        Database(host).Execute("UPDATE conversations SET quiet_since = $long", ("$long", DateTimeOffset.UnixEpoch));
        host.Clock.Advance(TimeSpan.FromSeconds(31));
        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM memories").Count == 2);
        await Tutti.HoldAsync();
        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM engine_requests WHERE purpose = 'Compare'").Count == 1);

        var added = Guid.Parse(Rows(host, $"SELECT id FROM memories WHERE id <> '{old}'")[0]);
        Assert.Equal(HttpStatusCode.NoContent, await DeleteAsync(host, bot, added));
        await Tutti.ReleaseAsync();
        host.Clock.Advance(TimeSpan.FromMinutes(11));

        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM extraction_batches") is ["Succeeded"]
            && Rows(host, "SELECT id FROM engine_requests WHERE handled_at IS NULL").Count == 0);
        Assert.Equal(["Rui drinks synthetic coffee"], Rows(host, "SELECT text FROM memories"));
        Assert.Empty(Rows(host, "SELECT id FROM messages WHERE extracted = 0"));
    }

    // Traces to: L2-022, L2-010
    [Fact]
    public async Task An_answer_in_progress_is_asked_for_again_without_the_memory()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var memory = Remember(host, bot, Known, null);
        await Tutti.HoldAsync();
        Assert.Contains(Known, await AskAsync(host, bot, "Where does Ana park the car?"));
        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM engine_requests") is ["Accepted"]);

        Assert.Equal(HttpStatusCode.NoContent, await DeleteAsync(host, bot, memory));

        Assert.DoesNotContain(Known, Bytes("tutti-bot.db") + Bytes("tutti-bot.db-wal"));
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 2);
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).EnumerateArray().Any(job => job.GetProperty("status").GetString() == "Cancelled"));
        await Tutti.ReleaseAsync();
        await host.TranscriptAsync(bot, messages => messages.Any(message => message.Sender == "Bot"));
        var prompts = (await Tutti.JobsAsync()).EnumerateArray()
            .Select(job => job.GetProperty("draft").GetProperty("prompt").GetString()!).Count(prompt => prompt.Contains(Known));
        Assert.Equal(1, prompts);
        Assert.Equal(["1|0|Cancelled", "1|1|Succeeded"], Rows(host, "SELECT attempt || '|' || rebuild || '|' || state FROM engine_requests ORDER BY rebuild"));
    }

    // Traces to: L2-022, L2-029
    [Fact]
    public async Task A_job_whose_send_ended_unclearly_is_looked_up_and_cancelled_not_sent_again()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var memory = Remember(host, bot, Known, null);
        await Tutti.HoldAsync();
        await Tutti.FaultAsync(new { kind = "lose-reply" });
        await host.SendAsync(bot, "Where does Ana park the car?");
        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM engine_requests WHERE next_try_at IS NOT NULL") is ["Unknown"]);

        Assert.Equal(HttpStatusCode.NoContent, await DeleteAsync(host, bot, memory));

        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).EnumerateArray().Select(job => (
            job.GetProperty("draft").GetProperty("prompt").GetString()!.Contains(Known),
            job.GetProperty("status").GetString() == "Cancelled")).ToHashSet().SetEquals([(true, true), (false, false)]));
    }

    // Traces to: L2-020
    [Fact]
    public async Task Another_bots_memory_is_not_found()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var memory = Remember(host, await host.CreateBotAsync("Finch"), Known, null);

        Assert.Equal(HttpStatusCode.NotFound, await DeleteAsync(host, bot, memory));

        Assert.Equal([Known], Rows(host, "SELECT text FROM memories"));
    }

    private static async Task<HttpStatusCode> DeleteAsync(RunningHost host, Guid bot, Guid memory)
    {
        using var response = await host.Client.DeleteAsync($"/api/bots/{bot}/memories/{memory}");
        return response.StatusCode;
    }

    /// <summary>Sends a message and gives the prompt that the model received for it.</summary>
    private async Task<string> AskAsync(RunningHost host, Guid bot, string text)
    {
        await host.SendAsync(bot, text);
        string? prompt = null;
        await Poll.UntilAsync(async () => (prompt = (await Tutti.JobsAsync()).EnumerateArray()
            .Select(job => job.GetProperty("draft").GetProperty("prompt").GetString()!)
            .FirstOrDefault(prompt => prompt.Contains(text, StringComparison.Ordinal))) is not null);
        return prompt!;
    }

    private static Task SettledAsync(RunningHost host) =>
        Poll.UntilAsync(() => Rows(host, "SELECT id FROM wake_ups WHERE state <> 'Done'").Count == 0);

    private static Guid Say(RunningHost host, Guid bot, string text)
    {
        var id = Guid.NewGuid();
        var database = Database(host);
        database.Execute(
            "INSERT INTO conversations (id, bot_id, quiet_since) VALUES ($id, $bot, $now)",
            ("$id", Guid.NewGuid()), ("$bot", bot), ("$now", host.Clock.GetUtcNow()));
        database.Execute(
            "INSERT INTO messages (id, conversation_id, bot_id, sender, channel, text, at) "
            + "SELECT $id, id, bot_id, 'Owner', 'Ui', $text, $now FROM conversations WHERE bot_id = $bot",
            ("$id", id), ("$bot", bot), ("$text", text), ("$now", host.Clock.GetUtcNow()));
        return id;
    }

    private static Guid Remember(RunningHost host, Guid bot, string text, Guid? source)
    {
        var id = Guid.NewGuid();
        var model = host.App.Services.GetRequiredService<IEmbeddingModel>();
        Database(host).Execute(
            "INSERT INTO memories (id, bot_id, type, text, vector, model, created_at, updated_at) "
            + "VALUES ($id, $bot, 'Fact', $text, $vector, $model, $now, $now)",
            ("$id", id), ("$bot", bot), ("$text", text), ("$vector", MemoryMarshal.AsBytes<float>(model.Embed(text)).ToArray()),
            ("$model", model.Name), ("$now", host.Clock.GetUtcNow()));
        if (source is not null)
        {
            Database(host).Execute(
                "INSERT INTO memory_sources (memory_id, bot_id, message_id) VALUES ($id, $bot, $source)",
                ("$id", id), ("$bot", bot), ("$source", source));
        }

        return id;
    }

    private string Bytes(string file)
    {
        using var stream = new FileStream(Path.Combine(Folder.Path, file), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream, Encoding.Latin1);
        return reader.ReadToEnd();
    }

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private static List<string> Rows(RunningHost host, string sql) => Database(host).Query(sql, row => row.GetString(0));
}
