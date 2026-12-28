using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Settings;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class DeliveryTests : HostTest
{
    private const string Waiting = "Pippa: An approval is waiting: “Send an email: Hello”. Decide in the Tutti Bot app on your computer.";

    // Traces to: L2-045, L2-062
    [Fact]
    public async Task An_undelivered_notice_is_sent_after_restart_and_a_sent_one_is_not()
    {
        await using var smtp = await FakeSmtpProcess.StartAsync();
        var stop = new ThrowingCrashPoint("before-notice", everyTime: true);
        await using (var first = await MailHost.StartAsync(Folder.Path, Tutti, smtp, stop))
        {
            Choose(first, "email");
            var bot = await AskAsync(first);
            await stop.Reached.WaitAsync(TimeSpan.FromSeconds(20));
            Assert.Equal(["Pending"], States(first));
            Assert.Empty(await smtp.MessagesAsync());

            // One that is answered first needs no notice any more.
            await AskAsync(first, bot);
            var answered = (await first.Client.GetFromJsonAsync<JsonElement>("/api/approvals"))[0].GetProperty("id").GetGuid();
            (await first.Client.PostAsync($"/api/approvals/{answered}/decline", null)).EnsureSuccessStatusCode();
            Assert.Equal(["Pending"], States(first));
        }

        await using (var second = await MailHost.StartAsync(Folder.Path, Tutti, smtp))
        {
            await Poll.UntilAsync(() => States(second) is ["Sent"]);
        }

        await using var third = await MailHost.StartAsync(Folder.Path, Tutti, smtp);
        await Task.Delay(500);
        Assert.Equal(["Sent"], States(third));
        var mail = Assert.Single(await smtp.MessagesAsync());
        Assert.Equal("ana@example.com", mail.GetProperty("to")[0].GetString());
        Assert.Contains("Subject: Pippa needs your approval", mail.GetProperty("data").GetString());
    }

    // Traces to: L2-045
    [Fact]
    public async Task A_notice_is_shown_here_and_goes_to_the_channel_the_owner_chose()
    {
        await using var host = await WhatsAppAsync();
        await FakeSidecarControl.CallAsync(Folder.Path, "/connect");
        var bot = await AskAsync(host);
        Assert.Empty(States(host));
        Choose(host, "whatsapp");
        await AskAsync(host, bot);

        await Poll.UntilAsync(() => States(host) is ["Sent"]);

        var sent = Assert.Single((await FakeSidecarControl.CallAsync(Folder.Path, "/")).GetProperty("sent").EnumerateArray());
        Assert.Equal(("+15550100001", Waiting), (sent.GetProperty("to").GetString(), sent.GetProperty("text").GetString()));
        Assert.Equal([sent.GetProperty("messageId").GetString()!], Rows(host, "SELECT id FROM sent_message_ids"));
        Assert.Equal(2, (await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).GetArrayLength());
    }

    // Traces to: L2-045
    [Fact]
    public async Task A_message_whose_delivery_fails_stays_here_with_that_state()
    {
        await using var host = await WhatsAppAsync();
        Choose(host, "whatsapp");
        var bot = await host.CreateBotAsync();

        host.App.Services.GetRequiredService<HostVoice>().Say(bot, "Synthetic notice");

        await Poll.UntilAsync(() => States(host) is ["Failed"]);
        Assert.Contains("Synthetic notice", await host.Client.GetStringAsync($"/api/bots/{bot}/messages"));
        Assert.Empty((await FakeSidecarControl.CallAsync(Folder.Path, "/")).GetProperty("sent").EnumerateArray());
    }

    // Traces to: L2-045
    [Fact]
    public async Task A_failed_message_is_sent_once_however_often_the_owner_asks_for_it_again()
    {
        await using var host = await WhatsAppAsync();
        Choose(host, "whatsapp");
        var bot = await host.CreateBotAsync("Pippa");
        host.App.Services.GetRequiredService<HostVoice>().Say(bot, "Synthetic notice");
        await Poll.UntilAsync(() => States(host) is ["Failed"]);
        await FakeSidecarControl.CallAsync(Folder.Path, "/connect");

        await DeliverAsync(HttpStatusCode.NoContent);
        await DeliverAsync(HttpStatusCode.NoContent);
        await Poll.UntilAsync(() => States(host) is ["Sent"]);
        await DeliverAsync(HttpStatusCode.NoContent);
        await Task.Delay(300);

        var sent = Assert.Single((await FakeSidecarControl.CallAsync(Folder.Path, "/")).GetProperty("sent").EnumerateArray());
        Assert.Equal("Pippa: Synthetic notice", sent.GetProperty("text").GetString());
        var other = await host.CreateBotAsync("Finch");
        await DeliverAsync(HttpStatusCode.NotFound, other);

        async Task DeliverAsync(HttpStatusCode expected, Guid? of = null)
        {
            var id = Rows(host, "SELECT id FROM messages")[0];
            using var answer = await host.Client.PostAsync($"/api/bots/{of ?? bot}/messages/{id}/deliver", null);
            Assert.Equal(expected, answer.StatusCode);
        }
    }

    // Traces to: L2-045
    [Fact]
    public async Task The_owner_is_told_once_that_Tutti_stopped_and_not_of_a_short_stop()
    {
        await using var smtp = await FakeSmtpProcess.StartAsync();
        await using var host = await MailHost.StartAsync(Folder.Path, Tutti, smtp);
        Choose(host, "email");
        var bot = await host.CreateBotAsync("Pippa");
        await Tutti.HoldAsync();
        await host.SendAsync(bot, "Hello");
        await Poll.UntilAsync(() => Rows(host, "SELECT state FROM engine_requests") is ["Accepted"]);

        await Tutti.StopAsync();
        await Poll.UntilAsync(() => host.App.Services.GetRequiredService<EngineStatus>().State == EngineState.Unreachable);
        await Task.Delay(300);
        Assert.Empty(States(host));
        for (var minutes = 0; minutes < 5; minutes++)
        {
            host.Clock.Advance(TimeSpan.FromMinutes(1));
            await Task.Delay(200);
        }

        await Poll.UntilAsync(() => States(host) is ["Sent"]);
        var mail = Assert.Single(await smtp.MessagesAsync()).GetProperty("data").GetString()!;
        Assert.Contains("Subject: Tutti Bot: a message", mail);
        Assert.Contains("Tutti is stopped.", mail);
        Assert.Equal(["tutti"], Rows(host, "SELECT kind FROM notices WHERE ended_at IS NULL"));

        await Tutti.ResumeAsync();
        await Poll.UntilAsync(() => host.App.Services.GetRequiredService<EngineStatus>().State == EngineState.Connected);
        await Poll.UntilAsync(() =>
        {
            host.Clock.Advance(TimeSpan.FromSeconds(2));
            return Rows(host, "SELECT kind FROM notices WHERE ended_at IS NULL").Count == 0;
        });
    }

    // Traces to: L2-045, L2-062
    [Fact]
    public async Task A_notice_cut_off_while_it_was_sent_is_unclear_and_not_sent_again()
    {
        await using var smtp = await FakeSmtpProcess.StartAsync();
        var copy = Path.Combine(Folder.Path, "after");
        var crash = new CrashInjector("after-notice", copy);
        await using (var first = await MailHost.StartAsync(Path.Combine(Folder.Path, "before"), Tutti, smtp, crash))
        {
            crash.Host = first;
            Choose(first, "email");
            await AskAsync(first);
            await Poll.UntilAsync(() => crash.Dead);
        }

        await using var second = await MailHost.StartAsync(copy, Tutti, smtp);
        await Task.Delay(500);
        Assert.Equal(["Unclear"], States(second));
        Assert.Single(await smtp.MessagesAsync());
    }

    /// <summary>Has a bot, a new one unless given, propose an email, which waits for the owner.</summary>
    private async Task<Guid> AskAsync(RunningHost host, Guid? known = null)
    {
        var before = Rows(host, "SELECT id FROM approvals").Count;
        await Tutti.ScriptAsync(new
        {
            output = new
            {
                actions = new[] { new { kind = "email.send", values = new { to = "a@shop.example", subject = "Hello", body = "Hi" }, reason = "Test" } },
                more = false,
            },
        });
        var bot = known ?? await host.CreateBotAsync("Pippa");
        await host.SendAsync(bot, "Write to the shop");
        await Poll.UntilAsync(() => Rows(host, "SELECT id FROM approvals").Count > before);
        return bot;
    }

    private async Task<RunningHost> WhatsAppAsync()
    {
        var host = await RunningHost.StartAsync(Folder.Path, Tutti, settings: new()
        {
            DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50), SidecarScript = FakeSidecarControl.Script,
        });
        await host.SignInAsync();
        (await host.Client.PutAsJsonAsync("/api/settings/whatsapp", new { ownerNumber = "+15550100001" })).EnsureSuccessStatusCode();
        await FakeSidecarControl.CallAsync(Folder.Path, "/");
        return host;
    }

    private static void Choose(RunningHost host, string channel) =>
        host.App.Services.GetRequiredService<ISettingStore>().Set("channels.notices", channel);

    private static List<string> States(RunningHost host) => Rows(host, "SELECT state FROM deliveries ORDER BY rowid");

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
