using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TuttiBot.Application.Secrets;
using TuttiBot.Infrastructure.Secrets;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class KeychainSecretsTests : HostTest
{
    // Traces to: L2-050
    [Fact]
    public async Task A_configured_host_reaches_Tutti_and_shows_no_secret_anywhere()
    {
        if (!OperatingSystem.IsMacOS())
        {
            return;
        }

        using var keychain = new TemporaryKeychain();
        ISecretStore store = new KeychainStore(keychain.Path);
        store.Set(SecretNames.TuttiToken, Tutti.Token);
        using var log = new CapturedLog();
        await using var host = await StartAsync(store, log);
        await host.SignInAsync();
        var bot = await host.CreateBotAsync();
        await host.SendAsync(bot, "Hello");
        await host.TranscriptAsync(bot, messages => messages.Count == 2);
        await FakeSidecarControl.CallAsync(Folder.Path, "/connect");

        var health = await host.Client.GetStringAsync("/api/health");
        var responses = health
            + await host.Client.GetStringAsync("/api/session")
            + await host.Client.GetStringAsync("/api/bots")
            + await host.Client.GetStringAsync($"/api/bots/{bot}/messages");
        Assert.Contains("\"Connected\"", health);
        var stateKey = store.Get(SecretNames.WhatsAppStateKey);
        Assert.NotNull(stateKey);
        using var ps = Process.Start(new ProcessStartInfo("/bin/ps", ["-A", "-ww", "-o", "command"])
        {
            RedirectStandardOutput = true,
        })!;
        var commands = await ps.StandardOutput.ReadToEndAsync();

        var files = Directory.EnumerateFiles(Folder.Path, "*", SearchOption.AllDirectories)
            .Where(path => Path.GetFileName(path) != "host.lock") // Held by the host, and empty.
            .Append(keychain.Path)
            .Select(path => File.ReadAllText(path, Encoding.Latin1))
            .ToList();
        foreach (var secret in new[] { Tutti.Token, stateKey })
        {
            Assert.All(files, text => Assert.False(text.Contains(secret), "A file holds a secret."));
            Assert.False(log.Text.Contains(secret), "The log holds a secret.");
            Assert.False(commands.Contains(secret), "A command line holds a secret.");
            Assert.False(responses.Contains(secret), "A response holds a secret.");
        }
    }

    // Traces to: L2-050
    [Fact]
    public async Task A_keychain_locked_at_start_starts_the_sidecar_once_unlocked()
    {
        if (!OperatingSystem.IsMacOS())
        {
            return;
        }

        using var keychain = new TemporaryKeychain();
        keychain.Lock();
        using var log = new CapturedLog();
        await using var host = await StartAsync(new KeychainStore(keychain.Path), log);
        var severalTries = host.Clock.GetUtcNow().AddSeconds(30);
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        while (host.Clock.GetUtcNow() < severalTries)
        {
            host.Clock.Advance(TimeSpan.FromSeconds(1));
            await Task.Delay(20, patience.Token);
        }

        Assert.Single(log.Text.Split('\n'), line => line.Contains("WhatsApp is off: The keychain is locked."));
        Assert.False(File.Exists(Path.Combine(Folder.Path, "whatsapp", "fake-control.json")));

        keychain.Unlock();

        await FakeSidecarControl.CallAsync(Folder.Path, "/");
    }

    private Task<RunningHost> StartAsync(ISecretStore store, CapturedLog log) => TestHosting.StartAsync(
        new HostSettings
        {
            DataFolder = Folder.Path,
            Port = 0,
            PollInterval = TimeSpan.FromMilliseconds(50),
            SidecarScript = FakeSidecarControl.Script,
        },
        Tutti.Url,
        replace: services =>
        {
            services.AddSingleton(store);
            services.AddSingleton<ILoggerProvider>(log);
        });
}
