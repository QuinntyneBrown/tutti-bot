using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using MimeKit;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Infrastructure.Email;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class EmailSendTests : HostTest
{
    private const string Password = "synthetic-mail-password";
    private const string Body = "Hello,\r\n\r\nPlease renew it at £412.60. 🎯\r\n.\r\nThank you";
    private readonly byte[] quote = RandomNumberGenerator.GetBytes(5000);

    // Traces to: L2-048, L2-039
    [Fact]
    public async Task The_sent_message_equals_the_approved_content()
    {
        await using var smtp = await FakeSmtpProcess.StartAsync();
        await using var host = await StartAsync(smtp, smtp.Port);
        var bot = await host.CreateBotAsync();
        var file = Watched(host, bot, "quote ü.pdf");
        // Research text never holds the sign of an address, so the host turns "(at)" back.
        var request = await ProposeAsync(host, bot, new { to = "broker(at)shop.example", subject = "Renewal of HB-204 – £250", body = Body, attachments = new[] { file } });
        Assert.Equal("broker@shop.example", request.GetProperty("values").GetProperty("to").GetString());
        Assert.Equal("quote ü.pdf", Assert.Single(request.GetProperty("files").EnumerateArray()).GetProperty("name").GetString());
        Assert.Empty(await smtp.MessagesAsync());
        // What was shown is sent, whatever becomes of the owner's file.
        await File.WriteAllTextAsync(file, "another quote");

        await ApproveAsync(host, request);

        await Poll.UntilAsync(() => State(host) == "Done");
        var sent = Assert.Single(await smtp.MessagesAsync());
        Assert.Equal(["broker@shop.example"], sent.GetProperty("to").EnumerateArray().Select(to => to.GetString()));
        Assert.Equal("bot@example.com", sent.GetProperty("from").GetString());
        using var mail = MimeMessage.Load(new MemoryStream(Encoding.Latin1.GetBytes(sent.GetProperty("data").GetString()!)));
        Assert.Equal("Renewal of HB-204 – £250", mail.Subject);
        Assert.Equal(Body.ReplaceLineEndings(), mail.TextBody!.ReplaceLineEndings().TrimEnd());
        var part = Assert.IsType<MimePart>(Assert.Single(mail.Attachments), exactMatch: false);
        Assert.Equal("quote ü.pdf", part.FileName);
        using var bytes = new MemoryStream();
        part.Content!.DecodeTo(bytes);
        Assert.Equal(quote, bytes.ToArray());

        var jobs = (await Tutti.JobsAsync()).GetRawText();
        Assert.DoesNotContain(Password, jobs);
        Assert.All((await Tutti.JobsAsync()).EnumerateArray(), job =>
            Assert.Contains("think", job.GetProperty("draft").GetProperty("title").GetString()));
    }

    // Traces to: L2-048
    [Theory]
    [InlineData("a@shop.example\r\nBcc: x@shop.example", "Hello", null)]
    [InlineData("a@shop.example, b@shop.example", "Hello", null)]
    [InlineData("a@shop.example", "Hello\nBcc: x@shop.example", null)]
    [InlineData("a@shop.example", "Hello\rx", null)]
    [InlineData("a@shop.example", "Hello", "outside")]
    [InlineData("a@shop.example", "Hello", "link")]
    [InlineData("a@shop.example", "Hello", "up")]
    [InlineData("a@shop.example", "Hello", "large")]
    public async Task An_email_that_does_not_fit_is_never_asked(string to, string subject, string? attached)
    {
        await using var host = await StartAsync(null, 587);
        var bot = await host.CreateBotAsync();
        var watched = Watched(host, bot, "quote.pdf");
        var secret = Path.Combine(Folder.Path, "synthetic-secret.txt");
        await File.WriteAllTextAsync(secret, "x");
        var path = attached switch
        {
            "outside" => secret,
            "up" => Path.Combine(Path.GetDirectoryName(watched)!, "..", "synthetic-secret.txt"),
            "link" => File.CreateSymbolicLink(Path.Combine(Path.GetDirectoryName(watched)!, "link.txt"), secret).FullName,
            _ => watched,
        };
        if (attached == "large")
        {
            using var large = File.OpenWrite(watched);
            large.SetLength((16 * 1024 * 1024) + 1);
        }

        await ScriptAsync(new { to, subject, body = "Hello", attachments = attached is null ? [] : new[] { path } });
        await host.SendAsync(bot, "Write to them");

        await Poll.UntilAsync(() => Rows(host, "SELECT kind FROM action_log").Count == 1);
        Assert.Empty(Rows(host, "SELECT id FROM approvals"));
    }

    // Traces to: L2-048
    [Fact]
    public async Task A_refused_connection_ends_failed_and_can_be_asked_again()
    {
        await using var smtp = await FakeSmtpProcess.StartAsync();
        var closed = await FakeSmtpProcess.StartAsync();
        await closed.DisposeAsync();
        await using var host = await StartAsync(smtp, closed.Port);
        var bot = await host.CreateBotAsync();
        var email = new { to = "a@shop.example", subject = "Hello", body = "Hello" };

        await ApproveAsync(host, await ProposeAsync(host, bot, email));

        await Poll.UntilAsync(() => State(host) == "Failed");
        await Poll.UntilAsync(() => Rows(host, "SELECT text FROM messages WHERE sender = 'Host'").Any(text =>
            text == "The email was not sent. localhost didn’t answer. Check the server name and port."));
        await SaveAsync(host, smtp.Port);
        await ApproveAsync(host, await ProposeAsync(host, bot, email));
        await Poll.UntilAsync(() => State(host) == "Done");
        Assert.Single(await smtp.MessagesAsync());
    }

    private async Task<RunningHost> StartAsync(FakeSmtpProcess? smtp, int port)
    {
        var roots = new MailRoots();
        if (smtp is not null)
        {
            roots.Extra.Add(smtp.Certificate);
        }

        var settings = new HostSettings { DataFolder = Path.Combine(Folder.Path, "data"), Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(settings, Tutti.Url, Tutti.Token, replace: services => services.AddSingleton(roots));
        await host.SignInAsync();
        await SaveAsync(host, port);
        return host;
    }

    private static async Task SaveAsync(RunningHost host, int port) => (await host.Client.PutAsJsonAsync(
        "/api/settings/email",
        new { server = "localhost", port, user = "bot@example.com", password = Password, ownerAddress = "ana@example.com" })).EnsureSuccessStatusCode();

    /// <summary>A file in a folder that the bot watches.</summary>
    private string Watched(RunningHost host, Guid bot, string name)
    {
        var folder = Directory.CreateDirectory(Path.Combine(Folder.Path, "watched")).FullName;
        var file = Path.Combine(folder, name);
        File.WriteAllBytes(file, quote);
        host.App.Services.GetRequiredService<Database>().Execute(
            "INSERT INTO watched_folders (bot_id, path) VALUES ($bot, $path)", ("$bot", bot), ("$path", folder));
        return file;
    }

    private Task ScriptAsync(object values) =>
        Tutti.ScriptAsync(new { output = new { actions = new[] { new { kind = "email.send", values, reason = "Test" } }, more = false } });

    private async Task<JsonElement> ProposeAsync(RunningHost host, Guid bot, object values)
    {
        await ScriptAsync(values);
        await host.SendAsync(bot, "Write to them");
        JsonElement pending = default;
        await Poll.UntilAsync(async () =>
            (pending = await host.Client.GetFromJsonAsync<JsonElement>("/api/approvals")).GetArrayLength() == 1);
        return pending[0];
    }

    private static async Task ApproveAsync(RunningHost host, JsonElement request) => (await host.Client.PostAsJsonAsync(
        $"/api/approvals/{request.GetProperty("id").GetGuid()}/approve", new { digest = request.GetProperty("digest").GetString() })).EnsureSuccessStatusCode();

    private static string State(RunningHost host) => Rows(host, "SELECT state FROM actions ORDER BY rowid DESC LIMIT 1").Single();

    private static List<string> Rows(RunningHost host, string sql) =>
        host.App.Services.GetRequiredService<Database>().Query(sql, row => row.GetString(0));
}
