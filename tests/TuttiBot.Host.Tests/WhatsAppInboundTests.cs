using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class WhatsAppInboundTests : HostTest
{
    private const string Owner = "+15550100001";
    private const string Other = "+15550100002";

    // Traces to: L2-047
    [Fact]
    public async Task A_message_from_another_number_is_dropped_and_not_stored()
    {
        await using var host = await WhatsAppAsync();
        await host.CreateBotAsync("Pippa");

        await ReceiveAsync("A", "Synthetic stranger", from: Other);
        await ReceiveAsync("B", "Synthetic group", chat: "15550100009-1@g.us", group: true);
        await ReceiveAsync("A", "Synthetic stranger", from: Other);
        // The owner's own words to someone else, when their own account is linked.
        await ReceiveAsync("C", "Synthetic friend", from: Other, fromMe: true);
        await ReceiveAsync("D", "Synthetic hello");

        await Poll.UntilAsync(() => Rows(host, "SELECT text FROM messages WHERE sender = 'Owner'") is ["Synthetic hello"]);
        Assert.Equal(2, (await ViewAsync(host)).GetProperty("dropped").GetInt32());
        foreach (var file in Directory.GetFiles(Folder.Path, "*", SearchOption.AllDirectories).Where(file => Path.GetFileName(file) != "host.lock"))
        {
            var text = await ReadDuringWritesAsync(file);
            Assert.DoesNotContain("Synthetic stranger", text);
            Assert.DoesNotContain("Synthetic group", text);
            Assert.DoesNotContain("Synthetic friend", text);
        }
    }

    // Traces to: L2-047
    [Fact]
    public async Task A_name_picks_the_bot_and_without_one_the_default_bot_answers()
    {
        await using var host = await WhatsAppAsync();
        var pippa = await host.CreateBotAsync("Pippa");
        var scout = await host.CreateBotAsync("Scout");
        var odd = await host.CreateBotAsync("Finch: prints");

        await ReceiveAsync("A", "scout : any news?");
        await ReceiveAsync("B", "Reminder: the dentist");
        await ReceiveAsync("C", "Finch: prints: how are they?");
        await Poll.UntilAsync(() => Sent(host).Count == 3);
        Assert.Equal([$"{scout} any news?", $"{pippa} Reminder: the dentist", $"{odd} how are they?"], Sent(host));

        using var refused = await host.Client.PutAsJsonAsync("/api/settings/default-bot", new { botId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        (await host.Client.PutAsJsonAsync("/api/settings/default-bot", new { botId = scout })).EnsureSuccessStatusCode();
        await ReceiveAsync("D", "Good morning");
        await Poll.UntilAsync(() => Sent(host).Count == 4);
        Assert.Equal($"{scout} Good morning", Sent(host)[3]);

        var view = await ViewAsync(host);
        Assert.Equal(("Scout", "Finch: prints"), (view.GetProperty("defaultBot").GetString(), view.GetProperty("otherBot").GetString()));
        Assert.Equal(JsonValueKind.String, view.GetProperty("lastMessageAt").ValueKind);
    }

    // Traces to: L2-047, L2-045
    [Fact]
    public async Task A_message_that_comes_again_is_handled_once_and_an_echo_is_not_heard()
    {
        await using var host = await WhatsAppAsync();
        await FakeSidecarControl.CallAsync(Folder.Path, "/connect");
        var bot = await host.CreateBotAsync("Pippa");
        await Tutti.ScriptAsync(Reply("Synthetic answer"));

        await ReceiveAsync("A", "Hello");
        await ReceiveAsync("A", "Hello");
        await Poll.UntilAsync(async () => (await OutgoingAsync()).Count == 1);

        var sent = (await OutgoingAsync()).Single();
        Assert.Equal((Owner, "Pippa: Synthetic answer"), (sent.GetProperty("to").GetString(), sent.GetProperty("text").GetString()));
        // The linked account hears what the host sends with it.
        await ReceiveAsync(sent.GetProperty("messageId").GetString()!, "Pippa: Synthetic answer", fromMe: true);
        await ReceiveAsync("B", "how's it going");
        await Poll.UntilAsync(async () => (await OutgoingAsync()).Count == 2);

        var shown = (await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/messages")).GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(["Owner", "Bot", "Owner", "Host"], shown.Select(message => message.GetProperty("sender").GetString()));
        Assert.All(shown, message => Assert.Equal("WhatsApp", message.GetProperty("channel").GetString()));
        Assert.StartsWith("Pippa: ", (await OutgoingAsync())[1].GetProperty("text").GetString());

        // What is asked here is answered here only.
        await Tutti.ScriptAsync(Reply("Synthetic answer here"));
        await host.SendAsync(bot, "Hello from the app");
        await host.TranscriptAsync(bot, messages => messages.Count == 6);
        await Task.Delay(300);
        Assert.Equal(2, (await OutgoingAsync()).Count);
    }

    // Traces to: L2-045
    [Fact]
    public async Task The_result_of_a_job_asked_for_on_WhatsApp_goes_there()
    {
        await using var host = await WhatsAppAsync();
        await FakeSidecarControl.CallAsync(Folder.Path, "/connect");
        Database(host).Execute("INSERT INTO settings (key, value) VALUES ('research.containment', '{}')");
        await host.CreateBotAsync("Scout");
        await Tutti.ScriptAsync(
            new { output = new { actions = new object[] { new { kind = "research.run", values = new { question = "What does it cost?" }, reason = "Test" } }, more = false } },
            new { output = new { summary = "Synthetic price", findings = Array.Empty<object>() } },
            Reply("It costs 99 EUR."));

        await ReceiveAsync("A", "Find a price");

        await Poll.UntilAsync(async () => (await OutgoingAsync()).Any(sent => sent.GetProperty("text").GetString() == "Scout: It costs 99 EUR."));
    }

    // Traces to: L2-047
    [Fact]
    public async Task A_message_that_is_not_read_is_kept_and_says_why()
    {
        await using var host = await WhatsAppAsync();
        await FakeSidecarControl.CallAsync(Folder.Path, "/connect");
        // Without a bot nobody can answer yet, so the helper keeps it.
        await ReceiveAsync("A", new string('a', 4001));
        await Task.Delay(300);
        Assert.Empty(Sent(host));
        var bot = await host.CreateBotAsync("Pippa");
        await Poll.UntilAsync(async () => (await OutgoingAsync()).Count == 1);
        Database(host).Execute("UPDATE bots SET status = 'Paused'");
        await ReceiveAsync("B", "Hello");
        await Poll.UntilAsync(async () => (await OutgoingAsync()).Count == 2);

        Assert.Equal(
            [
                "Pippa: That’s over 4,000 characters. I saved it but haven’t read it. Please send a shorter part.",
                "Pippa: I’m paused. Your message is saved; resume me in the app.",
            ],
            (await OutgoingAsync()).Select(sent => sent.GetProperty("text").GetString()));
        Assert.Equal([$"{bot} {new string('a', 4001)}", $"{bot} Hello"], Sent(host));
    }

    private static async Task<string> ReadDuringWritesAsync(string file)
    {
        // SQLite may briefly lock the shared-memory file. Inspect every file and propagate a persistent error.
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                using var held = new StreamReader(new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
                return await held.ReadToEndAsync();
            }
            catch (IOException) when (attempt < 10)
            {
                await Task.Delay(25);
            }
        }
    }

    private static object Reply(string text) =>
        new { output = new { actions = new object[] { new { kind = "message.owner", values = new { text }, reason = "Test" } }, more = false } };

    private static Database Database(RunningHost host) => host.App.Services.GetRequiredService<Database>();

    private static List<string> Rows(RunningHost host, string sql) => Database(host).Query(sql, row => row.GetString(0));

    private static List<string> Sent(RunningHost host) =>
        Rows(host, "SELECT bot_id || ' ' || text FROM messages WHERE sender = 'Owner' ORDER BY rowid");

    private static Task<JsonElement> ViewAsync(RunningHost host) => host.Client.GetFromJsonAsync<JsonElement>("/api/whatsapp");

    private async Task<List<JsonElement>> OutgoingAsync() =>
        [.. (await FakeSidecarControl.CallAsync(Folder.Path, "/")).GetProperty("sent").EnumerateArray()];

    private Task ReceiveAsync(string id, string text, string from = Owner, string? chat = null, bool fromMe = false, bool group = false) =>
        FakeSidecarControl.CallAsync(Folder.Path, "/receive", new
        {
            type = "message", id, from, chat = chat ?? from, fromMe, group, text, at = "2026-05-01T09:00:00Z",
        });

    private async Task<RunningHost> WhatsAppAsync()
    {
        var host = await RunningHost.StartAsync(Folder.Path, Tutti, settings: new()
        {
            DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50), SidecarScript = FakeSidecarControl.Script,
        });
        await host.SignInAsync();
        (await host.Client.PutAsJsonAsync("/api/settings/whatsapp", new { ownerNumber = Owner })).EnsureSuccessStatusCode();
        await FakeSidecarControl.CallAsync(Folder.Path, "/");
        return host;
    }
}
