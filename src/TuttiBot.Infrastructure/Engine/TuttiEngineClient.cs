using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Secrets;
using TuttiBot.Application.Settings;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Infrastructure.Engine;

/// <summary>
/// Tutti's documented client API over HTTP (L2-027). Certificates are checked by the operating system's
/// trust, with no option to skip it.
/// </summary>
public sealed class TuttiEngineClient(HttpClient http, ISettingStore settings, ISecretStore secrets) : IEngineClient
{
    public async Task<EngineClientInfo> GetClientAsync(CancellationToken cancellation)
    {
        using var json = await ReadAsync(HttpMethod.Get, "api/client", null, null, cancellation);
        return Client(json.RootElement);
    }

    public async Task<EngineClientInfo> CheckClientAsync(Uri address, string token, CancellationToken cancellation)
    {
        using var request = Request(HttpMethod.Get, "api/client", address, token);
        using var response = await SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellation);
        try
        {
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellation));
            return Client(json.RootElement);
        }
        catch (Exception strange) when (strange is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new EngineRefusedException((int)response.StatusCode, "The answer is not Tutti's.");
        }
    }

    public async Task<CreatedJob> CreateJobAsync(string body, string key, CancellationToken cancellation)
    {
        using var json = await ReadAsync(HttpMethod.Post, "api/jobs", body, key, cancellation);
        var root = json.RootElement;
        return new CreatedJob(root.GetProperty("jobId").GetGuid(), root.GetProperty("deduplicated").GetBoolean(), Waiting(root));
    }

    public Task<IReadOnlyList<JobSummary>> FindJobsAsync(string query, CancellationToken cancellation) =>
        ListAsync($"api/jobs?q={Uri.EscapeDataString(query)}&limit=200", cancellation);

    public Task<IReadOnlyList<JobSummary>> ListActiveAsync(CancellationToken cancellation) =>
        ListAsync("api/jobs?status=active&limit=200", cancellation);

    public async Task<JobDetail> GetJobAsync(Guid jobId, CancellationToken cancellation)
    {
        using var json = await ReadAsync(HttpMethod.Get, $"api/jobs/{jobId:D}", null, null, cancellation);
        var root = json.RootElement;
        string? output = null;
        string? summary = null;
        if (root.TryGetProperty("result", out var result))
        {
            output = result.TryGetProperty("output", out var value) ? value.GetRawText() : null;
            summary = result.TryGetProperty("summary", out var said) ? said.GetString() : null;
        }

        return new JobDetail(
            jobId, Status(root), root.GetProperty("attemptCount").GetInt32(), output, summary, Waiting(root))
        {
            CreatedAt = Time(root, "createdAt"),
            StartedAt = Time(root, "startedAt"),
            CompletedAt = Time(root, "completedAt"),
        };
    }

    public async Task CancelJobAsync(Guid jobId, CancellationToken cancellation)
    {
        using var json = await ReadAsync(HttpMethod.Post, $"api/jobs/{jobId:D}/cancel", null, null, cancellation);
    }

    public async Task<NativeScheduleInfo> CreateScheduleAsync(NativeScheduleSpec spec, CancellationToken cancellation)
    {
        var body = JsonSerializer.Serialize(new { name = spec.Name, cron = spec.Cron, prompt = spec.Prompt });
        using var json = await ReadAsync(HttpMethod.Post, "api/client/schedules", body, null, cancellation);
        return Schedule(json.RootElement);
    }

    public async Task<IReadOnlyList<NativeScheduleInfo>> ListSchedulesAsync(CancellationToken cancellation)
    {
        using var json = await ReadAsync(HttpMethod.Get, "api/client/schedules", null, null, cancellation);
        return json.RootElement.EnumerateArray().Select(Schedule).ToList();
    }

    public Task DeleteScheduleAsync(Guid scheduleId, CancellationToken cancellation) =>
        SendNoContentAsync(HttpMethod.Delete, $"api/client/schedules/{scheduleId:D}", cancellation);

    public async Task<NativeWorkflowInfo> CreateWorkflowAsync(NativeWorkflowSpec spec, CancellationToken cancellation)
    {
        var body = JsonSerializer.Serialize(new { name = spec.Name, steps = spec.Steps });
        using var json = await ReadAsync(HttpMethod.Post, "api/client/workflows", body, null, cancellation);
        return Workflow(json.RootElement);
    }

    public async Task<IReadOnlyList<NativeWorkflowInfo>> ListWorkflowsAsync(CancellationToken cancellation)
    {
        using var json = await ReadAsync(HttpMethod.Get, "api/client/workflows", null, null, cancellation);
        return json.RootElement.EnumerateArray().Select(Workflow).ToList();
    }

    public Task DeleteWorkflowAsync(Guid workflowId, CancellationToken cancellation) =>
        SendNoContentAsync(HttpMethod.Delete, $"api/client/workflows/{workflowId:D}", cancellation);

    public async IAsyncEnumerable<JobEvent> FollowAsync(
        Guid jobId, string? lastEventId, [EnumeratorCancellation] CancellationToken cancellation)
    {
        using var request = Request(HttpMethod.Get, $"api/jobs/{jobId:D}/events");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
        if (lastEventId is not null)
        {
            request.Headers.Add("Last-Event-ID", lastEventId);
        }

        using var response = await SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellation);
        await using var stream = await response.Content.ReadAsStreamAsync(cancellation);
        using var reader = new StreamReader(stream);

        // The answer alone tells that Tutti is there. A job with nothing new says no more for a while.
        yield return new JobEvent(null, "keepalive", "");
        string? id = null;
        string? type = null;
        var data = new StringBuilder();
        while (await LineAsync(reader, cancellation) is { } line)
        {
            if (line.StartsWith(':'))
            {
                yield return new JobEvent(null, "keepalive", "");
            }
            else if (line.Length == 0)
            {
                if (type is not null)
                {
                    yield return new JobEvent(id, type, data.ToString());
                }

                type = null;
                data.Clear();
            }
            else if (line.StartsWith("id: ", StringComparison.Ordinal))
            {
                id = line[4..];
            }
            else if (line.StartsWith("event: ", StringComparison.Ordinal))
            {
                type = line[7..];
            }
            else if (line.StartsWith("data: ", StringComparison.Ordinal))
            {
                data.Append(line[6..]);
            }
        }
    }

    /// <summary>The next line. Tutti sends a comment every 20 s, so after a minute without a line the stream is dead.</summary>
    private static async Task<string?> LineAsync(StreamReader reader, CancellationToken cancellation)
    {
        using var patience = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        patience.CancelAfter(TimeSpan.FromMinutes(1));
        try
        {
            return await reader.ReadLineAsync(patience.Token);
        }
        catch (Exception dropped) when (dropped is IOException
            || (dropped is OperationCanceledException && !cancellation.IsCancellationRequested))
        {
            throw new EngineUnavailableException("The stream dropped.");
        }
    }

    private async Task<IReadOnlyList<JobSummary>> ListAsync(string path, CancellationToken cancellation)
    {
        using var json = await ReadAsync(HttpMethod.Get, path, null, null, cancellation);
        return json.RootElement.GetProperty("items").EnumerateArray()
            .Select(job => new JobSummary(job.GetProperty("jobId").GetGuid(), job.GetProperty("title").GetString()!, Status(job)))
            .ToList();
    }

    private static EngineClientInfo Client(JsonElement client)
    {
        var schedules = false;
        var workflows = false;
        if (client.TryGetProperty("permissions", out var permissions) && permissions.ValueKind == JsonValueKind.Object)
        {
            schedules = permissions.TryGetProperty("schedules", out var s) && s.GetBoolean();
            workflows = permissions.TryGetProperty("workflows", out var w) && w.GetBoolean();
        }

        return new(client.GetProperty("id").GetGuid(), client.GetProperty("name").GetString()!, schedules, workflows);
    }

    private static NativeScheduleInfo Schedule(JsonElement item) => new(
        item.GetProperty("id").GetGuid(),
        item.GetProperty("name").GetString()!,
        item.GetProperty("cron").GetString()!,
        item.GetProperty("prompt").GetString()!);

    private static NativeWorkflowInfo Workflow(JsonElement item) => new(
        item.GetProperty("id").GetGuid(),
        item.GetProperty("name").GetString()!,
        item.GetProperty("steps").EnumerateArray().Select(s => s.GetString()!).ToList());

    private static JobStatus Status(JsonElement job) => Enum.Parse<JobStatus>(job.GetProperty("status").GetString()!);

    private static DateTimeOffset? Time(JsonElement job, string name) =>
        job.TryGetProperty(name, out var at) ? at.GetDateTimeOffset() : null;

    private static JobWaiting? Waiting(JsonElement job) => job.TryGetProperty("waiting", out var waiting)
        ? JobWaiting.Read(waiting)
        : null;

    private HttpRequestMessage Request(HttpMethod method, string path)
    {
        string? address;
        string? token;
        try
        {
            address = settings.Get(SettingKeys.EngineAddress);
            token = secrets.Get(SecretNames.TuttiToken);
        }
        catch (SecretStoreUnavailableException unavailable)
        {
            throw new EngineUnavailableException(unavailable.Message, EngineState.NotConfigured);
        }

        if (address is null || token is null)
        {
            throw new EngineUnavailableException("Tutti is not set up yet.", EngineState.NotConfigured);
        }

        return Request(method, path, new Uri(address), token);
    }

    private static HttpRequestMessage Request(HttpMethod method, string path, Uri address, string token)
    {
        var request = new HttpRequestMessage(method, new Uri(address, path));
        // The token goes over HTTPS, or over HTTP to this computer only.
        if (request.RequestUri!.Scheme != Uri.UriSchemeHttps && !request.RequestUri.IsLoopback)
        {
            throw new EngineUnavailableException("Tutti's address must use https.", EngineState.NotConfigured);
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, HttpCompletionOption completion, CancellationToken cancellation)
    {
        HttpResponseMessage response;
        try
        {
            response = await http.SendAsync(request, completion, cancellation);
        }
        catch (HttpRequestException failure)
        {
            // Other failures to set up TLS, such as a server that speaks plain HTTP, name no certificate.
            var untrusted = failure.InnerException is AuthenticationException refused
                && refused.Message.Contains("certificate", StringComparison.OrdinalIgnoreCase);
            throw untrusted
                ? new EngineUnavailableException("This computer does not trust Tutti's certificate.", EngineState.CertificateNotTrusted)
                : new EngineUnavailableException(failure.Message);
        }
        catch (TaskCanceledException) when (!cancellation.IsCancellationRequested)
        {
            throw new EngineUnavailableException("Tutti did not answer in time.");
        }

        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        using (response)
        {
            var status = response.StatusCode;
            if (status == HttpStatusCode.Unauthorized)
            {
                throw new EngineUnavailableException("Tutti refused the token.", EngineState.TokenRejected);
            }

            if (status == HttpStatusCode.TooManyRequests || (int)status >= 500)
            {
                throw new EngineUnavailableException(
                    $"Tutti answered {(int)status}.", retryAfter: response.Headers.RetryAfter?.Delta);
            }

            var title = $"Tutti answered {(int)status}.";
            try
            {
                using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellation));
                title = problem.RootElement.GetProperty("title").GetString() ?? title;
            }
            catch (Exception unreadable) when (unreadable is JsonException or KeyNotFoundException or InvalidOperationException)
            {
                // Not problem details.
            }

            throw new EngineRefusedException((int)status, title);
        }
    }

    private async Task<JsonDocument> ReadAsync(
        HttpMethod method, string path, string? body, string? key, CancellationToken cancellation)
    {
        using var request = Request(method, path);
        if (body is not null)
        {
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        }

        if (key is not null)
        {
            request.Headers.Add("Idempotency-Key", key);
        }

        using var response = await SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellation);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellation));
    }

    private async Task SendNoContentAsync(HttpMethod method, string path, CancellationToken cancellation)
    {
        using var request = Request(method, path);
        using var response = await SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellation);
    }
}
