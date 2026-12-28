using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using TuttiBot.Application;
using TuttiBot.Host;
using TuttiBot.Host.Security;

namespace TuttiBot.Testing;

/// <summary>The real host on a free port over one data folder, with the outside adapters replaced.</summary>
public sealed class RunningHost : IAsyncDisposable
{
    private readonly ClockPump pump;

    private RunningHost(WebApplication app, ClockPump pump)
    {
        App = app;
        this.pump = pump;
        Url = new Uri(app.Services.GetRequiredService<HostAddress>().Url);
        Client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }) { BaseAddress = Url };
    }

    public WebApplication App { get; }

    public Uri Url { get; }

    public FakeTimeProvider Clock => pump.Clock;

    /// <summary>Has no session until <see cref="SignInAsync"/>.</summary>
    public HttpClient Client { get; }

    public static async Task<RunningHost> StartAsync(
        string dataFolder, TuttiDoubleProcess? tutti = null, ICrashPoint? crash = null, HostSettings? settings = null)
    {
        settings ??= new HostSettings { DataFolder = dataFolder, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        return await TestHosting.StartAsync(settings, tutti?.Url, tutti?.Token, crash);
    }

    internal static RunningHost Around(WebApplication app, ClockPump pump) => new(app, pump);

    public string SignInLink() => App.Services.GetRequiredService<SignInLinks>().Create();

    public async Task SignInAsync()
    {
        using var response = await Client.GetAsync(new Uri(SignInLink()).PathAndQuery);
        if (response.StatusCode != HttpStatusCode.Redirect)
        {
            throw new InvalidOperationException($"Sign in answered {response.StatusCode}.");
        }

        var cookie = response.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
        var token = response.Headers.Location!.OriginalString.Split("#token=")[1];
        Client.DefaultRequestHeaders.Add("Cookie", cookie);
        Client.DefaultRequestHeaders.Add(Sessions.Header, token);
    }

    public async Task<Guid> CreateBotAsync(string name = "Scout", string purpose = "Watch synthetic prices")
    {
        using var response = await Client.PostAsJsonAsync("/api/bots", new { name, purpose });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    public async Task SendAsync(Guid botId, string text)
    {
        using var response = await Client.PostAsJsonAsync($"/api/bots/{botId}/messages", new { text });
        response.EnsureSuccessStatusCode();
    }

    /// <summary>Lets a day pass in three parts, using the session between them so that it does not expire.</summary>
    public async Task PassDayAsync()
    {
        foreach (var _ in Enumerable.Range(0, 3))
        {
            Clock.Advance(TimeSpan.FromHours(8));
            (await Client.GetAsync("/api/bots")).EnsureSuccessStatusCode();
        }
    }

    /// <summary>The transcript once <paramref name="until"/> holds for it, read for at most 20 s.</summary>
    public async Task<IReadOnlyList<(string Sender, string Text)>> TranscriptAsync(
        Guid botId, Func<IReadOnlyList<(string Sender, string Text)>, bool> until)
    {
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (true)
        {
            var page = await Client.GetFromJsonAsync<JsonElement>($"/api/bots/{botId}/messages", patience.Token);
            var messages = page.GetProperty("items").EnumerateArray()
                .Select(m => (m.GetProperty("sender").GetString()!, m.GetProperty("text").GetString()!))
                .ToList();
            if (until(messages))
            {
                return messages;
            }

            await Task.Delay(50, patience.Token);
        }
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await App.StopAsync();
        await App.DisposeAsync();
        pump.Dispose();
    }
}
