using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Secrets;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class ConnectTests : HostTest
{
    // Traces to: L2-027, L2-050
    [Fact]
    public async Task A_checked_token_is_stored_only_in_the_credential_store()
    {
        using var log = new CapturedLog();
        await using var host = await StartAsync(log);

        var (status, answer) = await ConnectAsync(host, Tutti.Url, Tutti.Token);

        Assert.Equal((HttpStatusCode.OK, "Test client"), (status, answer.GetProperty("clientName").GetString()));
        Assert.Equal(Tutti.Token, Store(host).Get(SecretNames.TuttiToken));
        var saved = await host.Client.GetStringAsync("/api/settings/engine");
        Assert.Contains("Test client", saved);

        var texts = Directory.EnumerateFiles(Folder.Path, "*", SearchOption.AllDirectories)
            .Where(path => Path.GetFileName(path) != "host.lock") // Held by the host, and empty.
            .Select(ReadShared)
            .Append(log.Text).Append(answer.GetRawText()).Append(saved);
        Assert.All(texts, text => Assert.False(text.Contains(Tutti.Token), "The token is outside the credential store."));

        // The kept token serves the address it was checked with, and no other.
        Assert.Equal(HttpStatusCode.OK, (await ConnectAsync(host, Tutti.Url, null)).Status);
        Assert.Equal("Paste the client token.", Problem(await ConnectAsync(host, new Uri("https://localhost:1"), null), "token"));

        var bot = await host.CreateBotAsync();
        await host.SendAsync(bot, "Hello");
        await host.TranscriptAsync(bot, messages => messages.Count == 2);
    }

    // Traces to: L2-027
    [Fact]
    public async Task A_refused_value_says_why_and_is_not_kept()
    {
        await using var host = await StartAsync();

        var rejected = await ConnectAsync(host, Tutti.Url, "synthetic-wrong");
        Assert.Equal("Tutti rejected this token (401). Create a new one.", Problem(rejected, "token"));
        Assert.Equal("Paste the client token.", Problem(await ConnectAsync(host, Tutti.Url, " "), "token"));
        Assert.StartsWith("This isn’t", Problem(await ConnectAsync(host, Tutti.Url, "two\r\nlines"), "token"));
        Assert.StartsWith("Use https.", Problem(await ConnectAsync(host, new Uri("http://tutti.example"), Tutti.Token), "address"));
        await Tutti.FaultAsync(new { kind = "status", status = 404 });
        Assert.StartsWith("What answers", Problem(await ConnectAsync(host, Tutti.Url, Tutti.Token), "address"));
        await Tutti.FaultAsync(new { kind = "status", status = 429, retryAfter = 30 });
        var busy = await ConnectAsync(host, Tutti.Url, Tutti.Token);
        Assert.Equal("It asks to wait 30 s. Then try again.", busy.Answer.GetProperty("detail").GetString());

        Assert.Null(Store(host).Get(SecretNames.TuttiToken));
        Assert.DoesNotContain("127.0.0.1", await host.Client.GetStringAsync("/api/settings/engine"));
    }

    // Traces to: L2-027
    [Fact]
    public async Task An_untrusted_certificate_is_refused_with_that_reason()
    {
        await using var untrusted = await UntrustedServer.StartAsync();
        await using var host = await StartAsync();

        var (status, answer) = await ConnectAsync(host, untrusted.Url, Tutti.Token);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Equal("This computer doesn’t trust Tutti’s certificate.", answer.GetProperty("title").GetString());
        Assert.Equal(0, untrusted.Requests);
        Assert.Null(Store(host).Get(SecretNames.TuttiToken));
    }

    // Traces to: L2-027
    [Fact]
    public async Task A_second_try_after_Tutti_returns_succeeds()
    {
        await using var host = await StartAsync();
        await Tutti.StopAsync();

        var (status, answer) = await ConnectAsync(host, Tutti.Url, Tutti.Token);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Equal("Tutti didn’t answer.", answer.GetProperty("title").GetString());

        await Tutti.ResumeAsync();
        Assert.Equal(HttpStatusCode.OK, (await ConnectAsync(host, Tutti.Url, Tutti.Token)).Status);
        Assert.Equal(EngineState.Connected, host.App.Services.GetRequiredService<EngineStatus>().State);
    }

    private async Task<RunningHost> StartAsync(CapturedLog? log = null)
    {
        var host = await TestHosting.StartAsync(
            new HostSettings { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) },
            replace: services =>
            {
                if (log is not null)
                {
                    services.AddSingleton<ILoggerProvider>(log);
                }
            });
        await host.SignInAsync();
        return host;
    }

    private static ISecretStore Store(RunningHost host) => host.App.Services.GetRequiredService<ISecretStore>();

    private static async Task<(HttpStatusCode Status, JsonElement Answer)> ConnectAsync(RunningHost host, Uri address, string? token)
    {
        using var response = await host.Client.PostAsJsonAsync("/api/settings/engine", new { address, token });
        return (response.StatusCode, await response.Content.ReadFromJsonAsync<JsonElement>());
    }

    private static string Problem((HttpStatusCode Status, JsonElement Answer) said, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, said.Status);
        return said.Answer.GetProperty("errors").GetProperty(field)[0].GetString()!;
    }

    private static string ReadShared(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        return new StreamReader(stream, Encoding.Latin1).ReadToEnd();
    }
}
