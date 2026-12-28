using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class StartTests : HostTest
{
    // Traces to: L2-075
    [Fact]
    public async Task Health_reports_the_schema_and_the_engine()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await host.SendAsync(bot, "Hello");
        await host.TranscriptAsync(bot, messages => messages.Count == 2);

        var health = await host.Client.GetFromJsonAsync<JsonElement>("/api/health");

        var latest = host.App.Services.GetRequiredService<MigrationRunner>().LatestVersion;
        Assert.Equal(latest, health.GetProperty("database").GetProperty("schema").GetInt32());
        Assert.Equal("Connected", health.GetProperty("engine").GetProperty("state").GetString());
    }

    // Traces to: L2-073
    [Fact]
    public async Task A_second_host_on_the_same_folder_exits_with_code_2()
    {
        await using var host = await SignedInAsync();

        var refused = await Assert.ThrowsAsync<StartupException>(() => RunningHost.StartAsync(Folder.Path));

        Assert.Equal(StartupException.AlreadyRunning, refused.ExitCode);
    }

    // Traces to: L2-073
    [Fact]
    public async Task A_taken_port_stops_the_start_with_code_3_and_says_why()
    {
        using var other = new TcpListener(System.Net.IPAddress.Loopback, 0);
        other.Start();
        var port = ((System.Net.IPEndPoint)other.LocalEndpoint).Port;

        var refused = await Assert.ThrowsAsync<StartupException>(
            () => RunningHost.StartAsync(Folder.Path, settings: new HostSettings { DataFolder = Folder.Path, Port = port }));

        Assert.Equal(StartupException.PortTaken, refused.ExitCode);
        Assert.Contains("port-taken", await File.ReadAllTextAsync(Path.Combine(Folder.Path, "startup-error.json")));
    }

    // Traces to: L2-043
    [Fact]
    public async Task The_page_is_served_for_every_screen_address_with_a_fresh_nonce()
    {
        using var ui = new TempFolder();
        await File.WriteAllTextAsync(Path.Combine(ui.Path, "index.html"), "<app-root ngCspNonce=\"__CSP_NONCE__\"></app-root>");
        await File.WriteAllTextAsync(Path.Combine(ui.Path, "main.js"), "1");
        await using var host = await RunningHost.StartAsync(
            Folder.Path, settings: new HostSettings { DataFolder = Folder.Path, Port = 0, UiFolder = ui.Path });

        using var first = await host.Client.GetAsync("/bots/abc/chat");
        using var second = await host.Client.GetAsync("/index.html");
        using var script = await host.Client.GetAsync("/main.js");
        using var missing = await host.Client.GetAsync("/missing.js");
        using var outside = await host.Client.GetAsync("/..%2F..%2Fetc%2Fhosts");

        var page = await first.Content.ReadAsStringAsync();
        Assert.DoesNotContain("__CSP_NONCE__", page);
        Assert.NotEqual(page, await second.Content.ReadAsStringAsync());
        Assert.Contains("'nonce-", first.Headers.GetValues("Content-Security-Policy").Single());
        Assert.Equal("text/javascript", script.Content.Headers.ContentType!.MediaType);
        Assert.Equal(System.Net.HttpStatusCode.NotFound, missing.StatusCode);
        Assert.DoesNotContain("localhost", await outside.Content.ReadAsStringAsync());
    }
}
