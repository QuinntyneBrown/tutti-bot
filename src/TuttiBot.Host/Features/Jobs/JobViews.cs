using System.Text.Encodings.Web;
using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Host.Features.Jobs;

/// <summary>Reads one job in full from saved state.</summary>
public sealed class JobViews(IJobListStore jobs, IEngineRequestStore requests, IActionStore actions, IWakeStore wakes, TimeProvider clock)
{
    private static readonly JsonSerializerOptions Readable =
        new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <returns>Null when there is no such job, or the owner deleted what it was about.</returns>
    public JobView? Find(Guid id)
    {
        if (jobs.Find(id) is not { } job || requests.Find(id) is not { } request)
        {
            return null;
        }

        var wakeUpId = request.WakeUpId ?? (request.ActionId is { } action ? actions.Find(action)?.WakeUpId : null);
        var wake = wakeUpId is { } known ? wakes.Find(known) : null;
        var (limit, local) = Sent(request);
        var needsDecision = request.State == RequestState.Unknown
            && request.JobId is null
            && request.FirstSentAt is { } first
            && clock.GetUtcNow() - first >= TimeSpan.FromDays(7);
        return new(
            JobRow.Of(job), request.JobId, wake?.Origin, wake?.CreatedAt, limit, local, request is { Attempt: > 1 } or { RetryOf: not null },
            Output(request.Result), needsDecision);
    }

    /// <summary>What the job was sent with. A thinking job's body is erased with its answer, and it always has the same.</summary>
    private static (int? Limit, bool Local) Sent(EngineRequest request)
    {
        if (request.Body.Length == 0)
        {
            return JobFactory.ThinkingPurposes.Contains(request.Purpose) ? (JobFactory.ThinkingSeconds, true) : (null, false);
        }

        using var draft = JsonDocument.Parse(request.Body);
        return (draft.RootElement.GetProperty("timeLimitSeconds").GetInt32(), draft.RootElement.GetProperty("localOnly").GetBoolean());
    }

    private static string? Output(string? json)
    {
        if (json is null)
        {
            return null;
        }

        using var output = JsonDocument.Parse(json);
        return output.RootElement.ValueKind == JsonValueKind.String
            ? output.RootElement.GetString()
            : JsonSerializer.Serialize(output.RootElement, Readable);
    }
}
