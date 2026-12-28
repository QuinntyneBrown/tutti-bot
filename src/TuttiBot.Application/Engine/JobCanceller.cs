using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>Cancels a job for the owner (L2-030). Its state stays until Tutti says that it stopped.</summary>
public sealed class JobCanceller(IEngineRequestStore requests, IEngineClient engine, JobUpdates updates, RequestSignals signals, EngineStatus status)
{
    private const int Conflict = 409;

    /// <returns>Null when there is no such job.</returns>
    public async Task<CancelOutcome?> CancelAsync(Guid id, CancellationToken cancellation)
    {
        var unsent = false;
        updates.Change(id, saved =>
        {
            // Tutti never had it, so it ends here.
            unsent = saved.State == RequestState.Saved && saved.FirstSentAt is null;
            return unsent ? saved with { State = RequestState.Cancelled } : saved;
        });
        switch (requests.Find(id))
        {
            case null or { Withdrawn: true }:
                return null;
            case { Ended: true } when unsent:
                signals.Ended(id);
                return CancelOutcome.Asked;
            case { Ended: true }:
                return CancelOutcome.AlreadyEnded;
            case { JobId: { } job }:
                return await StopAsync(job, cancellation);
            default:
                return CancelOutcome.NotKnownYet;
        }
    }

    private async Task<CancelOutcome> StopAsync(Guid job, CancellationToken cancellation)
    {
        try
        {
            await engine.CancelJobAsync(job, cancellation);
            return CancelOutcome.Asked;
        }
        catch (EngineRefusedException refusal) when (refusal.Status == Conflict)
        {
            return CancelOutcome.AlreadyEnded;
        }
        catch (EngineUnavailableException failure)
        {
            status.Report(failure.State);
            return CancelOutcome.TuttiDidNotAnswer;
        }
    }
}
