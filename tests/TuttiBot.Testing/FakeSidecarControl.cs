using System.Net.Http.Json;
using System.Text.Json;

namespace TuttiBot.Testing;

/// <summary>Drives the fake sidecar the host started over one data folder.</summary>
public static class FakeSidecarControl
{
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(5) };

    public static string Script => Path.Combine(Repository.Root, "tests", "fakes", "fake-sidecar.mjs");

    /// <summary>What the sidecar says of itself once one is running that satisfies <paramref name="until"/>.</summary>
    public static async Task<JsonElement> CallAsync(
        string dataFolder, string path, object? body = null, Func<JsonElement, bool>? until = null)
    {
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var file = Path.Combine(dataFolder, "whatsapp", "fake-control.json");
        while (true)
        {
            try
            {
                var url = JsonDocument.Parse(await File.ReadAllTextAsync(file, patience.Token))
                    .RootElement.GetProperty("url").GetString();
                using var response = await Client.PostAsJsonAsync($"{url}{path}", body ?? new { }, patience.Token);
                var answer = await response.Content.ReadFromJsonAsync<JsonElement>(patience.Token);
                if (until is null || until(answer))
                {
                    return answer;
                }
            }
            catch (Exception failure) when (failure is IOException or HttpRequestException or JsonException)
            {
                // Not started yet, or restarting.
            }

            await Task.Delay(50, patience.Token);
        }
    }
}
