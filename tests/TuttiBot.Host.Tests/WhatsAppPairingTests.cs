using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class WhatsAppPairingTests : IDisposable
{
    private readonly TempFolder data = new();

    public void Dispose() => data.Dispose();

    // Traces to: L2-046
    [Fact]
    public async Task A_link_is_remembered_after_a_restart_until_pairing_starts_again()
    {
        await using (var first = await StartAsync(FakeSidecarControl.Script))
        {
            await SaveAsync(first, "+44 (7700) 900-456");
            await PairAsync(first);
            await UntilAsync(first, view => Text(view, "code") == "synthetic-pairing-code" && !view.GetProperty("linked").GetBoolean());
            await FakeSidecarControl.CallAsync(data.Path, "/connect");
            var linked = await UntilAsync(first, view => Text(view, "state") == "connected");
            Assert.True(linked.GetProperty("linked").GetBoolean());
            Assert.Null(Text(linked, "code"));
        }

        await using var host = await StartAsync(FakeSidecarControl.Script);
        var view = await UntilAsync(host, view => Text(view, "state") == "disconnected");
        Assert.True(view.GetProperty("linked").GetBoolean());
        Assert.Equal("+447700900456", Text(view, "ownerNumber"));
        await PairAsync(host);
        await UntilAsync(host, view => Text(view, "code") is not null && !view.GetProperty("linked").GetBoolean());

        (await host.Client.PostAsync("/api/whatsapp/unpair", null)).EnsureSuccessStatusCode();
        await FakeSidecarControl.CallAsync(data.Path, "/receive", new { type = "qr", code = "late", expiresAt = "2026-05-01T09:00:00Z" });
        await Task.Delay(200);
        view = await UntilAsync(host, view => Text(view, "state") == "loggedOut");
        Assert.Null(Text(view, "code"));
        Assert.Null(Text(view, "ended"));
    }

    // Traces to: L2-046
    [Theory]
    [InlineData(null)]
    [InlineData("07700 900456")]
    [InlineData("+44 synthetic")]
    [InlineData("+0123456789")]
    [InlineData("+1234567890123456")]
    public async Task A_number_without_a_country_code_is_refused_and_nothing_is_paired(string? number)
    {
        await using var host = await StartAsync(FakeSidecarControl.Script);

        using var saved = await host.Client.PutAsJsonAsync("/api/settings/whatsapp", new { ownerNumber = number });
        using var paired = await host.Client.PostAsync("/api/whatsapp/pair", null);

        Assert.Equal(HttpStatusCode.BadRequest, saved.StatusCode);
        Assert.Contains("country code", await saved.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.BadRequest, paired.StatusCode);
    }

    // Traces to: L2-046
    [Fact]
    public async Task Pairing_without_a_sidecar_says_that_it_did_not_start()
    {
        await using var host = await StartAsync(Path.Combine(data.Path, "none.js"));
        await SaveAsync(host, "+15550100001");

        using var answer = await host.Client.PostAsync("/api/whatsapp/pair", null);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, answer.StatusCode);
        Assert.Contains("didn’t start", (await answer.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString());
    }

    private async Task<RunningHost> StartAsync(string script)
    {
        var host = await TestHosting.StartAsync(new() { DataFolder = data.Path, Port = 0, SidecarScript = script });
        await host.SignInAsync();
        return host;
    }

    private static async Task SaveAsync(RunningHost host, string number) =>
        (await host.Client.PutAsJsonAsync("/api/settings/whatsapp", new { ownerNumber = number })).EnsureSuccessStatusCode();

    private static async Task PairAsync(RunningHost host) =>
        (await host.Client.PostAsync("/api/whatsapp/pair", null)).EnsureSuccessStatusCode();

    private static async Task<JsonElement> UntilAsync(RunningHost host, Func<JsonElement, bool> holds)
    {
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (true)
        {
            var view = await host.Client.GetFromJsonAsync<JsonElement>("/api/whatsapp", patience.Token);
            if (holds(view))
            {
                return view;
            }

            await Task.Delay(50, patience.Token);
        }
    }

    private static string? Text(JsonElement view, string name) => view.GetProperty(name).GetString();
}
