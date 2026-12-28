using System.Net.Http.Headers;
using System.Net.Http.Json;
using TuttiBot.Application.Channels;

namespace TuttiBot.Infrastructure.Channels;

public sealed class HttpWhatsAppSidecar(HttpClient http, SidecarSession session) : IWhatsAppSidecar
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(10);

    public async Task ReadyAsync(CancellationToken stopping)
    {
        try
        {
            await session.ReadyAsync(stopping).WaitAsync(Patience, stopping);
        }
        catch (TimeoutException late)
        {
            throw new SidecarUnavailableException("The WhatsApp helper didn’t start.", late);
        }
    }

    public async Task<string?> StatusAsync(CancellationToken stopping)
    {
        var (port, secret) = (session.Port, session.Secret);
        if (port == 0 || secret is null)
        {
            return null;
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, $"http://127.0.0.1:{port}/status");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secret);
        try
        {
            using var response = await http.SendAsync(request, stopping);
            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>(stopping);
            return body?.GetValueOrDefault("state");
        }
        catch (Exception failure) when (failure is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            return null;
        }
    }

    public Task PairAsync(CancellationToken stopping) => PostAsync("pair", null, stopping);

    public Task UnpairAsync(CancellationToken stopping) => PostAsync("unpair", null, stopping);

    public Task SendAsync(string deliveryId, string messageId, string to, string text, CancellationToken stopping) =>
        PostAsync("send", JsonContent.Create(new { deliveryId, messageId, to, text }), stopping);

    private async Task PostAsync(string path, HttpContent? body, CancellationToken stopping)
    {
        var (port, secret) = (session.Port, session.Secret);
        if (port == 0 || secret is null)
        {
            throw new SidecarUnavailableException("The WhatsApp sidecar is not running.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, $"http://127.0.0.1:{port}/{path}") { Content = body };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secret);
        try
        {
            using var response = await http.SendAsync(request, stopping);
            if (!response.IsSuccessStatusCode)
            {
                throw new SidecarUnavailableException($"The WhatsApp sidecar answered {(int)response.StatusCode}.", unclear: (int)response.StatusCode >= 500);
            }
        }
        catch (Exception failure) when (failure is HttpRequestException || (failure is TaskCanceledException && !stopping.IsCancellationRequested))
        {
            var refused = (failure as HttpRequestException)?.HttpRequestError == HttpRequestError.ConnectionError;
            throw new SidecarUnavailableException("The WhatsApp sidecar did not answer.", failure, unclear: !refused);
        }
    }
}
