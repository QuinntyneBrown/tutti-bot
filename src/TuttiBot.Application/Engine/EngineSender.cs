using Microsoft.Extensions.Logging;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>The outbox worker: sends each saved request with its saved key and body until Tutti has it.</summary>
public sealed partial class EngineSender(
    IEngineRequestStore requests,
    IEngineClient engine,
    EngineStatus status,
    RequestSignals signals,
    TimeProvider clock,
    ILogger<EngineSender> logger)
{
    // One hour inside Tutti's 24-hour key period, to cover clock differences (ADR 0006).
    private static readonly TimeSpan KeyPeriod = TimeSpan.FromHours(23);
    private static readonly TimeSpan AskAfter = TimeSpan.FromDays(7);

    public async Task SendDueAsync(CancellationToken cancellation)
    {
        foreach (var due in requests.DueToSend(clock.GetUtcNow()))
        {
            await SendAsync(due, cancellation);
        }
    }

    private async Task SendAsync(EngineRequest request, CancellationToken cancellation)
    {
        var now = clock.GetUtcNow();
        try
        {
            if (request.FirstSentAt is { } first && now - first >= KeyPeriod)
            {
                // The key may have expired, so look for the job by the ID in its title before sending.
                var found = (await engine.FindJobsAsync(request.Id.ToString("N"), cancellation)).FirstOrDefault();
                if (found is not null)
                {
                    Accept(request, found.JobId, null);
                    return;
                }

                if (now - first >= AskAfter)
                {
                    // A finished job may have left the list; the owner is asked before anything is sent again.
                    requests.Save(request with { State = RequestState.Unknown, NextTryAt = now + TimeSpan.FromDays(1) });
                    return;
                }
            }

            request = request with { State = RequestState.Sending, FirstSentAt = request.FirstSentAt ?? now };
            requests.Save(request);
            var created = await engine.CreateJobAsync(request.Body, request.Key, cancellation);
            Accept(request, created.JobId, created.Waiting?.Message);
        }
        catch (EngineUnavailableException failure)
        {
            status.Report(failure.State);
            var failures = request.SendFailures + 1;
            var delay = failure.RetryAfter ?? TimeSpan.FromSeconds(Math.Min(300, 5 * Math.Pow(2, Math.Min(failures, 7) - 1)));
            requests.Save(request with
            {
                State = request.FirstSentAt is null ? RequestState.Saved : RequestState.Unknown,
                SendFailures = failures,
                NextTryAt = now + delay,
            });
        }
        catch (EngineRefusedException refusal)
        {
            LogRefused(logger, request.Id, refusal.Status);
            requests.Save(request with { State = RequestState.Refused });
            signals.Ended(request.Id);
        }
    }

    private void Accept(EngineRequest request, Guid jobId, string? waiting)
    {
        status.Report(EngineState.Connected);
        requests.Save(request with { State = RequestState.Accepted, JobId = jobId, NextTryAt = null, WaitingMessage = waiting });
    }

    [LoggerMessage(1, LogLevel.Error, "Tutti refused request {RequestId} with status {Status}")]
    private static partial void LogRefused(ILogger logger, Guid requestId, int status);
}
