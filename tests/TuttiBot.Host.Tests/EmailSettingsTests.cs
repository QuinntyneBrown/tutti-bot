using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Secrets;
using TuttiBot.Infrastructure.Email;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class EmailSettingsTests : HostTest
{
    private const string Password = "synthetic-mail-password";

    // Traces to: L2-048, L2-050
    [Fact]
    public async Task The_password_is_stored_only_in_the_credential_store()
    {
        await using (var host = await SignedInAsync())
        {
            using var saved = await SaveAsync(host, 587);
            Assert.Equal(HttpStatusCode.OK, saved.StatusCode);

            var shown = await host.Client.GetStringAsync("/api/settings/email");
            Assert.Contains("mail.example.com", shown);
            Assert.Contains("\"passwordStored\":true", shown);
            Assert.DoesNotContain(Password, shown + await saved.Content.ReadAsStringAsync());
            Assert.Equal(Password, host.App.Services.GetRequiredService<ISecretStore>().Get(SecretNames.MailPassword));

            // A blank one keeps it, but only for the server and user it was given for.
            using var kept = await SaveAsync(host, 465, password: null);
            Assert.Equal(HttpStatusCode.OK, kept.StatusCode);
            using var elsewhere = await SaveAsync(host, 465, password: null, server: "other.example.com");
            Assert.Equal(HttpStatusCode.BadRequest, elsewhere.StatusCode);
            Assert.Contains("\"port\":465", await host.Client.GetStringAsync("/api/settings/email"));
        }

        Assert.All(Directory.EnumerateFiles(Folder.Path, "*", SearchOption.AllDirectories), file =>
            Assert.DoesNotContain(Password, Encoding.Latin1.GetString(File.ReadAllBytes(file))));
    }

    // Traces to: L2-048
    [Fact]
    public async Task A_test_message_reaches_the_server_over_TLS()
    {
        await using var smtp = await FakeSmtpProcess.StartAsync();
        await using var host = await StartAsync(smtp);
        await SaveAsync(host, smtp.Port, server: "localhost");

        using var sent = await host.Client.PostAsync("/api/settings/email/test", null);

        Assert.Equal(HttpStatusCode.NoContent, sent.StatusCode);
        var message = Assert.Single(await smtp.MessagesAsync());
        Assert.Equal("ana@example.com", message.GetProperty("to")[0].GetString());
        // The fake accepts a sign-in only over TLS.
        Assert.Equal("bot@example.com", message.GetProperty("user").GetString());
        Assert.Contains("Subject: Tutti Bot can send you email", message.GetProperty("data").GetString());
    }

    // Traces to: L2-048
    [Theory]
    [InlineData("none", true, "didn’t offer TLS")]
    [InlineData("starttls", false, "didn’t present a valid TLS certificate")]
    [InlineData("other-name", true, "didn’t present a valid TLS certificate")]
    public async Task A_server_without_valid_TLS_gets_nothing_and_the_next_try_succeeds(string kind, bool trusted, string why)
    {
        await using var bad = await FakeSmtpProcess.StartAsync(
            kind == "none" ? "none" : "starttls", kind == "other-name" ? "mail.example.com" : "localhost");
        await using var good = await FakeSmtpProcess.StartAsync();
        await using var host = await StartAsync(trusted ? [bad, good] : [good]);
        await SaveAsync(host, bad.Port, server: "localhost");

        using var refused = await host.Client.PostAsync("/api/settings/email/test", null);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, refused.StatusCode);
        Assert.Contains(why, (await refused.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString());
        Assert.Empty(await bad.MessagesAsync());

        await SaveAsync(host, good.Port, server: "localhost");
        using var sent = await host.Client.PostAsync("/api/settings/email/test", null);
        Assert.Equal(HttpStatusCode.NoContent, sent.StatusCode);
        Assert.Single(await good.MessagesAsync());
    }

    // Traces to: L2-048
    [Fact]
    public async Task Settings_that_do_not_fit_are_refused_and_nothing_is_kept()
    {
        await using var host = await SignedInAsync();
        using var untold = await host.Client.PostAsync("/api/settings/email/test", null);
        Assert.Equal(HttpStatusCode.BadRequest, untold.StatusCode);

        using var refused = await host.Client.PutAsJsonAsync("/api/settings/email", new
        {
            server = "https://mail.example.com", port = 0, user = "", password = "", ownerAddress = "ana@example.com\r\nBcc: x@example.com",
        });

        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        var errors = (await refused.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.Equal(["ownerAddress", "password", "port", "server", "user"], errors.EnumerateObject().Select(error => error.Name).Order());
        Assert.Contains("\"server\":null", await host.Client.GetStringAsync("/api/settings/email"));
    }

    private async Task<RunningHost> StartAsync(params FakeSmtpProcess[] trusted)
    {
        var roots = new MailRoots();
        foreach (var smtp in trusted)
        {
            roots.Extra.Add(smtp.Certificate);
        }

        var host = await TestHosting.StartAsync(new() { DataFolder = Folder.Path, Port = 0 }, replace: services => services.AddSingleton(roots));
        await host.SignInAsync();
        return host;
    }

    private static Task<HttpResponseMessage> SaveAsync(
        RunningHost host, int port, string? password = Password, string server = "mail.example.com") =>
        host.Client.PutAsJsonAsync("/api/settings/email", new { server, port, user = "bot@example.com", password, ownerAddress = "ana@example.com" });
}
