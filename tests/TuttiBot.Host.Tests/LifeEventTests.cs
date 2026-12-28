using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Records;
using TuttiBot.Application.Settings;
using TuttiBot.Domain.Records;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class LifeEventTests : HostTest
{
    private static readonly DateOnly Birthday = new(2027, 1, 9);

    // Traces to: L2-024, L2-023
    [Fact]
    public async Task A_proposed_delete_keeps_the_record_until_approved()
    {
        await using var host = await SignedInAsync();
        var (bot, contact) = (await host.CreateBotAsync(), await ContactAsync(host, "Priya R."));
        await ProposeAsync(host, bot, "records.delete", new { type = "contact", id = contact.Id });

        var asked = await WaitingAsync(host);
        Assert.Equal("Contact: Priya R.", asked.GetProperty("current").GetProperty("record").GetString());
        Assert.NotNull(Store(host).Find(RecordType.Contact, contact.Id));

        // The owner decides on the record as it is now, not as it was.
        Assert.True(Store(host).TrySave(contact with { Notes = "Moved" }, null, contact.WrittenAt));
        Assert.Equal(HttpStatusCode.Conflict, (await AnswerAsync(host, asked, "approve")).StatusCode);
        Assert.NotNull(Store(host).Find(RecordType.Contact, contact.Id));

        Assert.Equal(HttpStatusCode.OK, (await AnswerAsync(host, await WaitingAsync(host), "approve")).StatusCode);
        await Poll.UntilAsync(() => Store(host).Find(RecordType.Contact, contact.Id) is null);
        Assert.Equal(["Done"], Database(host).Query("SELECT state FROM actions WHERE kind = 'records.delete'", row => row.GetString(0)));
    }

    // Traces to: L2-024, L2-062
    [Fact]
    public async Task A_restart_keeps_the_request_and_declining_keeps_the_record()
    {
        Contact contact;
        await using (var first = await SignedInAsync())
        {
            var bot = await first.CreateBotAsync();
            contact = await ContactAsync(first, "Priya R.");
            await ProposeAsync(first, bot, "records.delete", new { type = "contact", id = contact.Id });
            await WaitingAsync(first);
        }

        await using var host = await SignedInAsync();
        Assert.NotNull(Store(host).Find(RecordType.Contact, contact.Id));
        Assert.Equal(HttpStatusCode.OK, (await AnswerAsync(host, await WaitingAsync(host), "decline")).StatusCode);
        await Task.Delay(300);
        Assert.NotNull(Store(host).Find(RecordType.Contact, contact.Id));
    }

    // Traces to: L2-023
    [Fact]
    public async Task A_life_event_has_its_date_title_and_contacts_and_is_listed_on_each()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var (nana, maya) = (await ContactAsync(host, "Nana Ifeoma"), await ContactAsync(host, "Maya Okafor"));
        await ProposeAsync(
            host, bot, "records.write",
            new { type = "event", date = "2027-01-09", title = "Nana’s 70th birthday", yearly = true, contactIds = new[] { nana.Id, maya.Id } });
        await Poll.UntilAsync(() => Store(host).EventsOf(nana.Id).Rows.Count == 1);

        var happens = Assert.Single(Store(host).EventsOf(maya.Id).Rows);
        Assert.Equal((Birthday, "Nana’s 70th birthday", true), (happens.Date, happens.Title, happens.Yearly));
        Assert.Equal(new[] { nana.Id, maya.Id }.Order(), happens.ContactIds.Order());
        Assert.Single(Store(host).EventsBetween(Birthday, Birthday).Rows);
        Assert.Empty(Store(host).EventsBetween(Birthday.AddDays(1), Birthday.AddDays(9)).Rows);
        Assert.StartsWith(
            $"- [{happens.Id}] 2027-01-09, every year, Nana’s 70th birthday, with ",
            Catalog(host).Run("contacts.events", JsonSerializer.SerializeToElement(new { contactId = nana.Id })).Rows.Single().Text);

        // A contact that is deleted leaves the event with the others.
        Assert.True(Store(host).TryDelete(RecordType.Contact, maya.Id, null, happens.WrittenAt));
        Assert.Equal([nana.Id], ((LifeEvent)Store(host).Find(RecordType.Event, happens.Id)!).ContactIds);
    }

    // Traces to: L2-023
    [Theory]
    [InlineData("""{"type":"event","date":"2027-02-30","title":"Renewal"}""")]
    [InlineData("""{"type":"event","title":"Renewal"}""")]
    [InlineData("""{"type":"event","date":"2027-02-05"}""")]
    [InlineData("""{"type":"event","date":"2027-02-05","title":"Renewal","contactIds":["00000000-0000-0000-0000-000000000001"]}""")]
    [InlineData("""{"type":"entity","name":"Harbour Brokers"}""")]
    [InlineData("""{"type":"invoice","name":"Harbour Brokers"}""")]
    [InlineData("""{"type":"entity","name":"Harbour Brokers","kind":"Insurance","notes":"No such field"}""")]
    public async Task A_record_without_what_its_type_needs_is_not_written(string values)
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();

        await ProposeAsync(host, bot, "records.write", JsonDocument.Parse(values).RootElement);
        await Poll.UntilAsync(() => Database(host).Query("SELECT COUNT(*) FROM wake_ups WHERE state = 'Done'", row => row.GetInt32(0)) is [1]);

        Assert.Empty(Store(host).SearchEntities("").Rows);
        Assert.Empty(Store(host).EventsBetween(DateOnly.MinValue, DateOnly.MaxValue).Rows);
    }

    // Traces to: L2-052, L2-023
    [Fact]
    public async Task A_record_of_a_research_result_is_marked_with_its_address_and_is_no_memory()
    {
        const string page = "https://harbourbrokers.example/team";
        await using var host = await SignedInAsync();
        host.App.Services.GetRequiredService<ISettingStore>().Set(SettingKeys.ContainmentCheck, """{"cli":"claude","on":"2026-12-28"}""");
        var bot = await host.CreateBotAsync();
        await Tutti.ScriptAsync(
            Step("research.run", new { question = "Who insures cars?" }),
            new { output = new { summary = "One broker", findings = new[] { new { text = "Harbour Brokers insures cars", url = page } } } },
            Step("records.write", new { type = "entity", name = "Harbour Brokers", kind = "Car insurance", source = page }));

        await host.SendAsync(bot, "Find a broker");
        await Poll.UntilAsync(() => Store(host).SearchEntities("harbour").Rows.Count == 1);

        var entity = Assert.Single(Store(host).SearchEntities("CAR ins").Rows);
        Assert.Equal((true, page, bot), (entity.Untrusted, entity.Source, entity.WrittenBy!.Value));
        Assert.Equal([0], Database(host).Query("SELECT COUNT(*) FROM memories WHERE text LIKE '%Harbour%'", row => row.GetInt32(0)));
    }

    private static object Step(string kind, object values) =>
        new { output = new { actions = new[] { new { kind, values, reason = "Test" } }, more = false } };

    private async Task ProposeAsync(RunningHost host, Guid bot, string kind, object values)
    {
        await Tutti.ScriptAsync(Step(kind, values));
        await host.SendAsync(bot, "Do it");
    }

    private static Task<Contact> ContactAsync(RunningHost host, string name)
    {
        var contact = new Contact(Guid.NewGuid(), name, "", null, null, "This app", host.Clock.GetUtcNow());
        Assert.True(Store(host).TrySave(contact, null, contact.WrittenAt));
        return Task.FromResult(contact);
    }

    private static async Task<JsonElement> WaitingAsync(RunningHost host)
    {
        JsonElement waiting = default;
        await Poll.UntilAsync(async () =>
        {
            waiting = await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals");
            return waiting.GetArrayLength() == 1;
        });
        return waiting[0];
    }

    private static Task<HttpResponseMessage> AnswerAsync(RunningHost host, JsonElement asked, string answer) => host.Client.PostAsJsonAsync(
        $"/api/approvals/{asked.GetProperty("id").GetString()}/{answer}", new { digest = asked.GetProperty("digest").GetString() });

    private static RecordQueryCatalog Catalog(RunningHost host) => host.App.Services.GetRequiredService<RecordQueryCatalog>();

    private static IRecordStore Store(RunningHost host) => host.App.Services.GetRequiredService<IRecordStore>();

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();
}
