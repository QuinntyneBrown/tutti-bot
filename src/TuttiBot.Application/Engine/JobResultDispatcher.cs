using System.Text.Json;
using System.Text.Json.Nodes;
using Json.Schema;
using Microsoft.Extensions.Logging;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Recovery;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Hands each ended request to the handler of its purpose and saves when that was done (L2-030).</summary>
public sealed partial class JobResultDispatcher(
    IEngineRequestStore requests,
    IEnumerable<IJobResultHandler> handlers,
    AnswerRetryPolicy retries,
    CheckSignals checks,
    ICrashPoint crash,
    TimeProvider clock,
    ILogger<JobResultDispatcher> logger)
{
    private readonly Dictionary<RequestPurpose, (IJobResultHandler Handler, JsonSchema? Schema)> byPurpose =
        handlers.ToDictionary(
            handler => handler.Purpose,
            handler => (handler, handler.OutputSchema is { } schema ? JsonSchema.FromText(schema) : null));

    private readonly Lock one = new();

    /// <summary>Whether a succeeded job's output fits what its purpose asks for (L2-028).</summary>
    public bool Fits(RequestPurpose purpose, string? output)
    {
        if (!byPurpose.TryGetValue(purpose, out var entry) || entry.Schema is null)
        {
            return true;
        }

        try
        {
            return output is not null && entry.Schema.Evaluate(JsonNode.Parse(output)).IsValid;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or ArgumentException)
        {
            return false; // Lone surrogates, repeated names.
        }
    }

    public void Dispatch()
    {
        lock (one)
        {
            foreach (var request in requests.Unhandled())
            {
                if (!byPurpose.TryGetValue(request.Purpose, out var entry))
                {
                    continue;
                }

                try
                {
                    crash.Reach(CrashPoints.BeforeHandling);
                    if (entry.Schema is not null && retries.TryAgain(request))
                    {
                        continue;
                    }

                    entry.Handler.Handle(request);
                    crash.Reach(CrashPoints.AfterHandling);
                    requests.MarkHandled(request.Id, clock.GetUtcNow());
                    if (request.ActionId is not null)
                    {
                        checks.Raise(request.BotId, JobEndedCheck.CheckName);
                    }
                }
                catch (Exception failure)
                {
                    LogFailed(logger, failure, request.Id);
                }
            }
        }
    }

    [LoggerMessage(1, LogLevel.Error, "Handling request {RequestId} failed and will be tried again")]
    private static partial void LogFailed(ILogger logger, Exception failure, Guid requestId);
}
