using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;

namespace TuttiBot.Testing;

/// <summary>The repository's Tutti double in its own Node process, on free loopback ports.</summary>
public sealed class TuttiDoubleProcess : IAsyncDisposable
{
    private readonly Process process;
    private readonly HttpClient control;

    private TuttiDoubleProcess(Process process, Uri url, Uri controlUrl, string token)
    {
        this.process = process;
        control = new HttpClient { BaseAddress = controlUrl };
        Url = url;
        Token = token;
    }

    public Uri Url { get; }

    public string Token { get; }

    public static async Task<TuttiDoubleProcess> StartAsync()
    {
        var start = new ProcessStartInfo("node")
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
        };
        start.ArgumentList.Add(Path.Combine(Repository.Root, "tools", "tests", "doubles", "run-tutti-double.mjs"));
        // Random, so a search for it matches no other process.
        start.Environment["TUTTI_TEST_TOKEN"] = $"synthetic-{Guid.NewGuid():N}";
        var process = Process.Start(start) ?? throw new InvalidOperationException("Node did not start.");
        var line = await process.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(30))
            ?? throw new InvalidOperationException("The Tutti double printed no address.");
        using var said = JsonDocument.Parse(line);
        return new TuttiDoubleProcess(
            process,
            new Uri(said.RootElement.GetProperty("url").GetString()!),
            new Uri(said.RootElement.GetProperty("controlUrl").GetString()!),
            said.RootElement.GetProperty("token").GetString()!);
    }

    /// <summary>Tutti answers no call until <see cref="ResumeAsync"/>.</summary>
    public Task StopAsync() => SendAsync("stop", new { });

    public Task ResumeAsync() => SendAsync("start", new { });

    /// <summary>Lets no job end whose title holds the text, until <see cref="ReleaseAsync"/>.</summary>
    public Task HoldAsync(string title = "") => SendAsync("hold", new { title });

    public Task ReleaseAsync() => SendAsync("release", new { });

    /// <summary>Keeps jobs Queued for the reason given, until called with no reason.</summary>
    public Task WaitAsync(object? waiting) => SendAsync("wait", waiting ?? new { });

    public Task FaultAsync(object fault) => SendAsync("fault", fault);

    public Task ScriptAsync(params object[] answers) => SendAsync("script", answers);

    public Task<JsonElement> JobsAsync() => SendAsync("jobs", new { });

    /// <summary>Every call so far, with its headers.</summary>
    public Task<JsonElement> RequestsAsync() => SendAsync("requests", new { });

    /// <summary>How many event streams are <c>open</c>, and the <c>most</c> that were at once.</summary>
    public Task<JsonElement> StreamsAsync() => SendAsync("streams", new { });

    /// <summary>Prints a line of a running job.</summary>
    public Task SayAsync(Guid jobId, string line) => SendAsync("say", new { id = jobId, line });

    /// <summary>Lets Tutti's own time pass, such as the 24 hours of an idempotency key.</summary>
    public Task AdvanceAsync(TimeSpan by) => SendAsync("advance", new { seconds = by.TotalSeconds });

    /// <summary>Enables or disables opt-in native schedule and workflow permissions on the double.</summary>
    public Task PermissionsAsync(bool schedules, bool workflows) =>
        SendAsync("permissions", new { schedules, workflows });

    /// <summary>Seeds schedules and workflows owned by another client for isolation tests.</summary>
    public Task SeedExternalAsync(object[]? schedules = null, object[]? workflows = null) =>
        SendAsync("seedExternal", new { schedules = schedules ?? [], workflows = workflows ?? [] });

    /// <summary>The calls so far that Tutti's client API does not document.</summary>
    public async Task<IReadOnlyList<string>> UndocumentedAsync() =>
        [.. (await SendAsync("undocumented", new { })).EnumerateArray().Select(call => call.GetString()!)];

    /// <summary>Fails the test when the host called anything outside the client API (L2-027).</summary>
    public async ValueTask DisposeAsync()
    {
        var strays = process.HasExited ? [] : await UndocumentedAsync();
        await EndAsync();
        if (strays.Count > 0)
        {
            throw new InvalidOperationException($"Not in Tutti's client API: {string.Join(", ", strays)}.");
        }
    }

    private async Task EndAsync()
    {
        control.Dispose();
        process.StandardInput.Close();
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        try
        {
            await process.WaitForExitAsync(patience.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
        }

        process.Dispose();
    }

    private async Task<JsonElement> SendAsync(string route, object body)
    {
        using var response = await control.PostAsJsonAsync(route, body);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
