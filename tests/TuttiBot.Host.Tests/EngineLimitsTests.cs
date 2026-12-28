using System.Net.Http.Json;
using System.Text.Json;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class EngineLimitsTests : HostTest
{
    private const string AskForToken =
        "Tutti rejected this computer’s token. The message is kept. Create a new token in Tutti and enter it at Set up.";

    // Traces to: L2-027
    [Fact]
    public async Task After_401_nothing_more_is_sent_until_a_new_token()
    {
        Guid first;
        int calls;
        await using (var host = await SignedInAsync())
        {
            (first, var second) = (await host.CreateBotAsync("Scout"), await host.CreateBotAsync("Finch"));
            await Tutti.FaultAsync(new { kind = "status", status = 401 });
            await host.SendAsync(first, "Hello");
            await Poll.UntilAsync(async () => await DetailAsync(host, first) == AskForToken);
            calls = await CallsAsync();

            await host.SendAsync(second, "Hello too");
            await PassAsync(host, TimeSpan.FromMinutes(10));

            Assert.Equal(AskForToken, await DetailAsync(host, second));
            Assert.Equal(calls, await CallsAsync());
            Assert.Equal(0, (await Tutti.JobsAsync()).GetArrayLength());
        }

        // A restart asks nothing either.
        await using var again = await SignedInAsync();
        await PassAsync(again, TimeSpan.FromMinutes(1));
        Assert.Equal(AskForToken, await DetailAsync(again, first));
        Assert.Equal(calls, await CallsAsync());

        using var connected = await again.Client.PostAsJsonAsync(
            "/api/settings/engine", new { address = Tutti.Url, token = Tutti.Token });
        connected.EnsureSuccessStatusCode();

        await again.TranscriptAsync(first, messages => messages.Count == 2);
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 2);
        Assert.Equal(2, (await CreatesAsync()).Count(key => key is not null));
    }

    // Traces to: L2-027
    [Fact]
    public async Task After_429_it_waits_as_long_as_Tutti_says()
    {
        await using var host = await SignedInAsync();
        var (first, second) = (await host.CreateBotAsync("Scout"), await host.CreateBotAsync("Finch"));
        await Tutti.FaultAsync(new { kind = "status", status = 429, retryAfter = 30 });
        await host.SendAsync(first, "Hello");
        await Poll.UntilAsync(async () => await CallsAsync() == 1);
        var refused = host.Clock.GetUtcNow();

        await host.SendAsync(second, "Hello too");
        // Real time passes too, so the last step ends well before the 30 s.
        while (host.Clock.GetUtcNow() < refused.AddSeconds(23))
        {
            await PassAsync(host, TimeSpan.FromSeconds(3));
            Assert.Equal(1, await CallsAsync());
        }

        await PassAsync(host, TimeSpan.FromSeconds(10));
        await host.TranscriptAsync(first, messages => messages.Count == 2);
        await host.TranscriptAsync(second, messages => messages.Count == 2);
        Assert.Equal(2, (await Tutti.JobsAsync()).GetArrayLength());
    }

    private static async Task PassAsync(RunningHost host, TimeSpan time)
    {
        foreach (var _ in Enumerable.Range(0, 5))
        {
            host.Clock.Advance(time / 5);
            await Task.Delay(60);
        }
    }

    private static async Task<string?> DetailAsync(RunningHost host, Guid bot)
    {
        var page = await host.Client.GetFromJsonAsync<JsonElement>($"/api/bots/{bot}/messages");
        return page.GetProperty("reply").TryGetProperty("detail", out var detail) ? detail.GetString() : null;
    }

    private async Task<int> CallsAsync() => (await Tutti.RequestsAsync()).GetArrayLength();

    /// <summary>The key of each job that Tutti took.</summary>
    private async Task<List<string?>> CreatesAsync() =>
        [.. (await Tutti.JobsAsync()).EnumerateArray().Select(job => job.GetProperty("draft").GetProperty("dedupKey").GetString()).Distinct()];
}
