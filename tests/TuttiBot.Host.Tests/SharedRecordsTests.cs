using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Records;
using TuttiBot.Domain.Records;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class SharedRecordsTests : HostTest
{
    // Traces to: L2-023, L2-024
    [Fact]
    public async Task A_record_one_bot_writes_is_read_by_another()
    {
        await using var host = await SignedInAsync();
        var (writer, reader) = (await host.CreateBotAsync("Scout"), await host.CreateBotAsync("Finch"));
        await WriteAsync(host, writer, new { type = "contact", name = " Priya Raman ", notes = "Class teacher", followUpOn = "2027-02-05" });

        await Tutti.ScriptAsync(Step(true, "records.query", new { query = "contacts.search", arguments = new { text = "TEACHER" } }), Step(false));
        await host.SendAsync(reader, "Who teaches the class?");
        await Poll.UntilAsync(async () => (await PromptsAsync()).Count == 3);

        var contact = Assert.Single(Store(host).SearchContacts("priya").Rows);
        Assert.Equal((writer, "Your message in this app", false), (contact.WrittenBy, contact.Source, contact.Untrusted));
        Assert.InRange(host.Clock.GetUtcNow() - contact.WrittenAt, TimeSpan.Zero, TimeSpan.FromMinutes(1));
        // Without a choice of the owner the first bot follows up.
        Assert.Equal((new DateOnly(2027, 2, 5), writer), (contact.FollowUp!.On, contact.FollowUp.BotIds.Single()));
        var prompt = (await PromptsAsync())[^1];
        Assert.Contains("contacts.search {\"text\":\"TEACHER\"}\n1 found.\n", prompt.ReplaceLineEndings("\n"));
        Assert.Contains(
            $"- [{contact.Id}] Priya Raman: Class teacher (follow up on 2027-02-05), written by Scout on {contact.WrittenAt:yyyy-MM-dd}, "
            + "source: Your message in this app",
            prompt);
    }

    // Traces to: L2-023
    [Fact]
    public async Task A_later_write_changes_only_the_fields_it_names()
    {
        await using var host = await SignedInAsync();
        var (first, second) = (await host.CreateBotAsync("Scout"), await host.CreateBotAsync("Finch"));
        await WriteAsync(host, first, new { type = "contact", name = "Priya", notes = "Teacher", followUpOn = "2027-02-05" });
        var before = Assert.Single(Store(host).SearchContacts("").Rows);

        await WriteAsync(host, second, new { type = "contact", id = before.Id, name = "Priya Raman" });
        var after = Assert.Single(Store(host).SearchContacts("").Rows);
        Assert.Equal((before.Id, "Priya Raman", "Teacher", second), (after.Id, after.Name, after.Notes, after.WrittenBy!.Value));
        Assert.Equal((before.FollowUp!.On, first), (after.FollowUp!.On, after.FollowUp.BotIds.Single()));

        await WriteAsync(host, second, new { type = "contact", id = before.Id, followUpOn = (string?)null });
        Assert.Null(Assert.Single(Store(host).SearchContacts("").Rows).FollowUp);
    }

    // Traces to: L2-024
    [Theory]
    [InlineData("SELECT * FROM contacts", """{"text":""}""")]
    [InlineData("contacts", """{"text":""}""")]
    [InlineData("contacts.search", """{"text":"","sql":"SELECT 1"}""")]
    [InlineData("contacts.search", """{}""")]
    [InlineData("contacts.search", "\"SELECT 1\"")]
    public async Task Sql_or_an_unknown_query_runs_nothing(string query, string arguments)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await WriteAsync(host, bot, new { type = "contact", name = "Priya" });
        await Tutti.ScriptAsync(
            Step(true, "records.query", new { query, arguments = System.Text.Json.JsonDocument.Parse(arguments).RootElement }), Step(false));

        await host.SendAsync(bot, "Look");
        await Poll.UntilAsync(async () => (await PromptsAsync()).Count == 3);

        Assert.DoesNotContain("What you looked up", (await PromptsAsync())[^1]);
        Assert.Equal([0], Database(host).Query("SELECT COUNT(*) FROM actions WHERE kind = 'records.query'", row => row.GetInt32(0)));
        Assert.Single(Store(host).SearchContacts("").Rows);
    }

    // Traces to: L2-024
    [Fact]
    public async Task Arguments_are_values_and_at_most_50_rows_come_with_a_count_of_the_rest()
    {
        await using var host = await SignedInAsync();
        var now = host.Clock.GetUtcNow();
        foreach (var name in Enumerable.Range(1, 80).Select(number => $"Match {number:00}").Append("100%_' OR '1'='1"))
        {
            Assert.True(Store(host).TrySave(new Contact(Guid.NewGuid(), name, "", null, null, "This app", now), null, now));
        }

        var found = Store(host).SearchContacts("match");
        Assert.Equal((50, 30, "Match 01"), (found.Rows.Count, found.Remaining, found.Rows[0].Name));
        Assert.All(["%", "_", "' OR '1'='1", "0%_'"], text => Assert.StartsWith("100", Assert.Single(Store(host).SearchContacts(text).Rows).Name));
        Assert.All(["\\", "x' OR 1=1 --", "\"", "M%h"], text => Assert.Empty(Store(host).SearchContacts(text).Rows));
        Assert.Equal((50, 31), (Store(host).SearchContacts("").Rows.Count, Store(host).SearchContacts("").Remaining));
    }

    // Traces to: L2-023
    [Fact]
    public async Task A_record_written_after_outside_text_is_marked_and_is_data_where_it_is_read()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await host.SendAsync(bot, "A page about brokers");
        await Poll.UntilAsync(async () => (await PromptsAsync()).Count == 1);
        Database(host).Execute("UPDATE messages SET untrusted = 1");
        await WriteAsync(host, bot, new { type = "contact", name = "Jordan Ellis", source = "https://harbourbrokers.example/team" });

        var contact = Assert.Single(Store(host).SearchContacts("").Rows);
        // The address is not in what woke the bot, so the host does not take the bot's word for it.
        Assert.Equal((true, "Text from outside this app"), (contact.Untrusted, contact.Source));

        var other = await host.CreateBotAsync("Finch");
        await Tutti.ScriptAsync(Step(true, "records.query", new { query = "contacts.search", arguments = new { text = "jordan" } }), Step(false));
        await host.SendAsync(other, "Who is Jordan?");
        await Poll.UntilAsync(async () => (await PromptsAsync()).Count == 4);
        Assert.Matches($"<<data id=\"[0-9A-F]+\" source=\"shared record\">> - \\[{contact.Id}\\] Jordan Ellis", (await PromptsAsync())[^1]);
    }

    // Traces to: L2-023, L2-062
    [Fact]
    public async Task A_write_that_a_stop_cut_off_adds_the_record_once()
    {
        Guid action;
        await using (var first = await SignedInAsync())
        {
            var bot = await first.CreateBotAsync();
            await WriteAsync(first, bot, new { type = "contact", name = "Priya" });
            action = Assert.Single(Store(first).SearchContacts("").Rows).Id;
            Database(first).Execute("DELETE FROM contacts");
            Database(first).Execute("UPDATE actions SET state = 'Running', ended_at = NULL WHERE id = $id", ("$id", action));
        }

        await using var host = await SignedInAsync();
        await Poll.UntilAsync(() => Store(host).SearchContacts("").Rows.Count == 1);
        Assert.False(Store(host).TrySave((Contact)Store(host).Find(RecordType.Contact, action)! with { Name = "Twice" }, action, host.Clock.GetUtcNow()));
        Assert.Equal("Priya", Assert.Single(Store(host).SearchContacts("").Rows).Name);
    }

    private static object Step(bool more, string? kind = null, object? values = null) =>
        new { output = new { actions = kind is null ? Array.Empty<object>() : [new { kind, values, reason = "Test" }], more } };

    private async Task WriteAsync(RunningHost host, Guid bot, object values)
    {
        await Tutti.ScriptAsync(Step(false, "records.write", values));
        var done = Written(host);
        await host.SendAsync(bot, "Keep this");
        await Poll.UntilAsync(() => Written(host) > done);
    }

    private static int Written(RunningHost host) => Database(host)
        .Query("SELECT COUNT(*) FROM actions WHERE kind = 'records.write' AND state = 'Done'", row => row.GetInt32(0))[0];

    private async Task<List<string>> PromptsAsync() =>
        [.. (await Tutti.JobsAsync()).EnumerateArray().Select(job => job.GetProperty("draft").GetProperty("prompt").GetString()!)];

    private static IRecordStore Store(RunningHost host) => host.App.Services.GetRequiredService<IRecordStore>();

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();
}
