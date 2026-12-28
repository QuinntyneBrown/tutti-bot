using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Channels;
using TuttiBot.Host;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class SidecarTests : IDisposable
{
    private readonly TempFolder data = new();

    public void Dispose() => data.Dispose();

    private HostSettings Settings => new()
    {
        DataFolder = data.Path,
        Port = 0,
        SidecarScript = FakeSidecarControl.Script,
    };

    private static async Task<string> WhatsAppStateAsync(RunningHost host, string expected)
    {
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (true)
        {
            var health = await host.Client.GetFromJsonAsync<JsonElement>("/api/health", patience.Token);
            var state = health.GetProperty("whatsapp").GetProperty("state").GetString()!;
            if (state == expected)
            {
                return state;
            }

            await Task.Delay(50, patience.Token);
        }
    }

    // Traces to: L2-063
    [Fact]
    public async Task A_sidecar_without_a_status_is_disconnected_after_a_minute_and_recovers()
    {
        await using var host = await TestHosting.StartAsync(Settings);
        await host.SignInAsync();
        await FakeSidecarControl.CallAsync(data.Path, "/connect");
        await WhatsAppStateAsync(host, "connected");
        await FakeSidecarControl.CallAsync(data.Path, "/silence");
        host.Clock.Advance(TimeSpan.FromSeconds(60));
        await WhatsAppStateAsync(host, "disconnected");
        var link = host.App.Services.GetRequiredService<WhatsAppState>();
        Assert.NotNull(link.DisconnectedAt);
        await FakeSidecarControl.CallAsync(data.Path, "/resume");
        host.Clock.Advance(TimeSpan.FromSeconds(11));
        await WhatsAppStateAsync(host, "connected");
        Assert.Null(link.DisconnectedAt);
    }

    // Traces to: L2-046
    [Fact]
    public async Task The_host_and_sidecar_reach_each_other_with_the_secret_of_the_run()
    {
        await using var host = await TestHosting.StartAsync(Settings);
        await host.SignInAsync();

        await FakeSidecarControl.CallAsync(data.Path, "/connect");
        await WhatsAppStateAsync(host, "connected");
        var sidecar = host.App.Services.GetRequiredService<IWhatsAppSidecar>();
        await sidecar.SendAsync("d1", "M1", "+15550100001", "Hello", CancellationToken.None);

        var answer = await FakeSidecarControl.CallAsync(data.Path, "/");
        Assert.Equal("Hello", answer.GetProperty("sent")[0].GetProperty("text").GetString());
    }

    // Traces to: L2-054, L2-046
    [Fact]
    public async Task A_program_that_does_not_start_is_tried_again()
    {
        var missing = Path.Combine(data.Path, OperatingSystem.IsWindows() ? "node.exe" : "node");
        await using var host = await TestHosting.StartAsync(Settings with { NodePath = missing });
        await host.SignInAsync();
        await WhatsAppStateAsync(host, "notRunning");

        var node = Environment.GetEnvironmentVariable("PATH")!.Split(Path.PathSeparator)
            .Select(folder => Path.Combine(folder, Path.GetFileName(missing))).First(File.Exists);
        File.Copy(node, missing);

        await WhatsAppStateAsync(host, "disconnected");
    }

    // Traces to: L2-046
    [Fact]
    public async Task The_real_sidecar_starts_and_with_no_linked_account_connects_to_nothing()
    {
        var script = Path.Combine(Repository.Root, "src", "whatsapp-sidecar", "dist", "sidecar.js");
        await using var host = await TestHosting.StartAsync(Settings with { SidecarScript = script });
        await host.SignInAsync();

        await WhatsAppStateAsync(host, "disconnected");
    }

    // Traces to: L2-046
    [Fact]
    public async Task A_message_arrives_unchanged()
    {
        var inbound = new RecordingInbound();
        await using var host = await TestHosting.StartAsync(
            Settings, replace: services => services.AddSingleton<IInboundWhatsApp>(inbound));
        const string Text = "  Scout:  two  spaces 🎯\n";

        await FakeSidecarControl.CallAsync(data.Path, "/receive", new
        {
            type = "message",
            id = "A",
            from = "+15550100001",
            chat = "+15550100001",
            fromMe = false,
            group = false,
            text = Text,
            at = "2026-05-01T09:00:00Z",
        });

        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (inbound.Messages.IsEmpty)
        {
            await Task.Delay(50, patience.Token);
        }

        Assert.Equal(Text, inbound.Messages.First().Text);
    }

    // Traces to: L2-046
    [Theory]
    [InlineData(null)]
    [InlineData("Bearer wrong")]
    public async Task Events_without_the_secret_are_refused(string? authorization)
    {
        await using var host = await TestHosting.StartAsync(Settings);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/sidecar/events")
        {
            Content = JsonContent.Create(new { type = "status", state = "connected", at = "2026-05-01T09:00:00Z" }),
        };
        if (authorization is not null)
        {
            request.Headers.Add("Authorization", authorization);
        }

        using var response = await host.Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // Traces to: L2-046
    [Fact]
    public async Task A_sidecar_that_exits_is_started_again_and_none_outlives_the_host()
    {
        int second;
        await using (var host = await TestHosting.StartAsync(Settings))
        {
            var first = (await FakeSidecarControl.CallAsync(data.Path, "/")).GetProperty("pid").GetInt32();

            await FakeSidecarControl.CallAsync(data.Path, "/exit");
            second = (await FakeSidecarControl.CallAsync(
                data.Path, "/", until: answer => answer.GetProperty("pid").GetInt32() != first))
                .GetProperty("pid").GetInt32();
        }

        Assert.Throws<ArgumentException>(() => Process.GetProcessById(second));
    }
}
