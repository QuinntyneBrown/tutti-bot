using Microsoft.Extensions.Logging;
using TuttiBot.Application.Recovery;
using TuttiBot.Application.Secrets;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>The outbox worker: sends each saved request with its saved key and body until Tutti has it.</summary>
public sealed partial class EngineSender(
    IEngineRequestStore requests,
    IEngineClient engine,
    EngineGate gate,
    DataConsent consent,
    EngineStatus status,
    RequestSignals signals,
    JobUpdates updates,
    ICallbackAddress callbacks,
    CallbackSecret secret,
    ICrashPoint crash,
    TimeProvider clock,
    ILogger<EngineSender> logger)
{
    // One hour inside Tutti's 24-hour key period, to cover clock differences (ADR 0006).
    public static readonly TimeSpan KeyPeriod = TimeSpan.FromHours(23);
    private static readonly TimeSpan ArrivesWithin = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan AskAfter = TimeSpan.FromDays(7);

    public async Task SendDueAsync(CancellationToken cancellation)
    {
        if (!consent.Given)
        {
            return;
        }

        await SettleWithdrawnAsync(cancellation);
        foreach (var due in requests.DueToSend(clock.GetUtcNow()))
        {
            // The host may not listen yet, or Tutti may not be called; the next round follows soon.
            if (callbacks.For(due.Id) is null || gate.Closed)
            {
                return;
            }

            // The owner may have deleted something it holds since the list was read.
            if (requests.Find(due.Id) is { Withdrawn: false })
            {
                await SendAsync(due, cancellation);
            }
        }
    }

    /// <summary>Tries each waiting request at once, because Tutti accepted a token.</summary>
    public void Resume()
    {
        foreach (var waiting in requests.DueToSend(DateTimeOffset.MaxValue))
        {
            updates.Change(waiting.Id, saved => saved.JobId is not null ? saved : saved with { NextTryAt = null });
        }

        signals.SendNow();
        signals.FollowNow();
    }

    /// <summary>
    /// Cancels the jobs whose prompt holds something the owner deleted. One whose send ended unclearly is looked up,
    /// not sent again: its text is gone from here.
    /// </summary>
    private async Task SettleWithdrawnAsync(CancellationToken cancellation)
    {
        foreach (var request in requests.Withdrawn())
        {
            try
            {
                if (request.FirstSentAt is { } sent)
                {
                    if (gate.Closed)
                    {
                        return;
                    }

                    var job = request.JobId ?? (await engine.FindJobsAsync(request.Id.ToString("N"), cancellation)).FirstOrDefault()?.JobId;
                    if (job is null && clock.GetUtcNow() - sent < ArrivesWithin)
                    {
                        continue;
                    }

                    if (job is { } known)
                    {
                        await engine.CancelJobAsync(known, cancellation);
                    }
                }
            }
            catch (EngineUnavailableException failure)
            {
                status.Report(failure.State);
                return;
            }
            catch (EngineRefusedException)
            {
                // The job has ended or is gone.
            }

            updates.Change(request.Id, saved => saved with { State = RequestState.Cancelled });
            signals.Ended(request.Id);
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

            // The address goes in once: a retry with another body would be refused (ADR 0006).
            request = request with
            {
                State = RequestState.Sending,
                FirstSentAt = request.FirstSentAt ?? now,
                Body = request.FirstSentAt is null ? CallbackDraft.Add(request.Body, callbacks.For(request.Id)) : request.Body,
            };
            updates.Change(request.Id, _ => request);
            if (requests.Find(request.Id) is null or { Ended: true })
            {
                return; // The owner has just cancelled it.
            }

            var body = CallbackDraft.WithSecret(request.Body, () => secret.For(request.Id));
            crash.Reach(CrashPoints.BeforeJobSent);
            var created = await engine.CreateJobAsync(body, request.Key, cancellation);
            crash.Reach(CrashPoints.AfterJobSent);
            Accept(request, created.JobId, created.Waiting);
        }
        catch (EngineUnavailableException failure)
        {
            status.Report(failure.State);
            var failures = request.SendFailures + 1;
            var delay = failure.RetryAfter ?? TimeSpan.FromSeconds(Math.Min(300, 5 * Math.Pow(2, Math.Min(failures, 7) - 1)));
            updates.Change(request.Id, saved => saved.JobId is not null ? saved : saved with
            {
                State = saved.FirstSentAt is null ? RequestState.Saved : RequestState.Unknown,
                SendFailures = failures,
                NextTryAt = now + delay,
            });
        }
        catch (SecretStoreUnavailableException)
        {
            status.Report(EngineState.NotConfigured);
            updates.Change(request.Id, saved => saved with { State = RequestState.Unknown, NextTryAt = now + TimeSpan.FromSeconds(30) });
        }
        catch (EngineRefusedException refusal)
        {
            LogRefused(logger, request.Id, refusal.Status);
            updates.Change(request.Id, saved => saved with { State = RequestState.Refused });
            signals.Ended(request.Id);
        }
    }

    private void Accept(EngineRequest request, Guid jobId, JobWaiting? waiting)
    {
        status.Report(EngineState.Connected);
        // A callback may already have reported the job, even its end.
        updates.Change(request.Id, saved => saved.JobId is not null ? saved : saved with
        {
            State = RequestState.Accepted, JobId = jobId, NextTryAt = null, WaitingMessage = waiting?.Message,
            WaitingReason = waiting?.Reason, WaitingUntil = waiting?.Until,
        });
        crash.Reach(CrashPoints.AfterJobId);
        signals.FollowNow();
    }

    [LoggerMessage(1, LogLevel.Error, "Tutti refused request {RequestId} with status {Status}")]
    private static partial void LogRefused(ILogger logger, Guid requestId, int status);
}
