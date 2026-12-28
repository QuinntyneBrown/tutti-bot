using TuttiBot.Application.Bots;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>
/// Asks once more, with a new key, when a job's answer does not fit what was asked for (L2-060). The retry is a saved
/// request, so a restart adds no third one.
/// </summary>
public sealed class AnswerRetryPolicy(IEngineRequestStore requests, CallBudget calls, JobFactory jobs, RequestSignals signals)
{
    /// <summary>Tutti's summary of a job whose output fails its schema (client API, Output).</summary>
    public const string Mismatch = "The output does not match the schema";

    /// <summary>True for an answer that Tutti or the host refused for its form.</summary>
    public static bool Unusable(EngineRequest request) =>
        request.State == RequestState.Failed && (request.JobStatus == JobStatus.Succeeded || request.Problem?.StartsWith(Mismatch, StringComparison.Ordinal) == true);

    /// <summary>True for the second unusable answer, which the owner has to hear of.</summary>
    public static bool GaveUp(EngineRequest request) => request.RetryOf is not null && Unusable(request);

    /// <summary>
    /// Sends the request once more, and the first answer then counts as handled. False when it already was a retry or
    /// the bot has no call left today. A thinking step is asked again by its wake-up, with a prompt of that moment.
    /// </summary>
    public bool TryAgain(EngineRequest request)
    {
        if (request.Purpose == RequestPurpose.Think || request.Withdrawn || request.RetryOf is not null || request.Body.Length == 0
            || !Unusable(request) || !calls.TryReserve(request.BotId))
        {
            return false;
        }

        requests.Replace(request, jobs.Again(request));
        signals.SendNow();
        return true;
    }
}
