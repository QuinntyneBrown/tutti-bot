using TuttiBot.Application.Engine;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Features.Chat;

/// <summary>Reads from saved state what becomes of the owner's last message, so it is the same after a restart.</summary>
public sealed class ReplyStatus(IWakeStore wakes, IEngineRequestStore requests, EngineStatus engine, DataConsent consent, AgentStateMonitor agent)
{
    /// <summary>Tutti's summary of a job whose output fails its schema (client API, Output).</summary>
    private const string Mismatch = "The output does not match the schema";

    public ReplyState For(Bot bot)
    {
        if (bot.Status == BotStatus.Paused)
        {
            return new(false, ReplyReason.Paused,
                $"{bot.Name} is paused. Your message is saved and no reply will follow until you resume.");
        }

        if (wakes.LastFromOwner(bot.Id) is not { } wake)
        {
            return new(false);
        }

        return wake.State switch
        {
            WakeState.Pending or WakeState.Handling => Waiting(wake),
            WakeState.Held when wake.HeldReason == HeldReason.DailyLimit => new(false, ReplyReason.DailyLimit,
                $"{bot.Name} has used all {bot.Limits.DailyCalls} calls today. Your message is saved; a reply follows after "
                + "midnight. “How’s it going?” still works."),
            WakeState.Done when wake is { More: true, StepCount: > 0 } && wake.StepCount >= bot.Limits.StepsPerWakeUp =>
                new(false, ReplyReason.StepLimit,
                    $"{bot.Name} stopped after {Steps(wake.StepCount)}, the limit for one wake-up. Send a message to continue."),
            WakeState.Done when wake.More && requests.FindStep(wake.Id, wake.StepCount + 1) is { Ended: true, State: not RequestState.Cancelled } last =>
                new(false, ReplyReason.InvalidAnswer,
                    last is { JobStatus: JobStatus.Failed, Problem: { } problem } && problem != Mismatch
                        ? $"The agent failed twice, so nothing was done. Tutti says: “{problem}”"
                        : "The model’s reply didn’t match the expected form twice, so nothing was done."),
            _ => new(false),
        };
    }

    private static string Steps(int count) => count == 1 ? "1 step" : $"{count} steps";

    private ReplyState Waiting(WakeUp wake)
    {
        var job = requests.FindStep(wake.Id, wake.StepCount + 1);
        var toDo = engine.State switch
        {
            _ when !consent.Given =>
                "Your message is saved. No job is sent until you say in Set up that you know what leaves this computer.",
            EngineState.TokenRejected => 
                "Tutti rejected this computer’s token. The message is kept. Create a new token in Tutti and enter it at Set up.",
            EngineState.NotConfigured => "Tutti isn’t set up yet. The message is kept.",
            _ => null,
        };
        if (toDo is not null)
        {
            return new(true, ReplyReason.Setup, toDo);
        }

        var stopped = engine.State == EngineState.Unreachable
            ? "Tutti isn’t answering. The message is kept and will be tried again."
            : null;
        var detail = stopped ?? job?.WaitingMessage ?? (job is null && agent.Pause is { Told: true } pause ? pause.Message : null);
        return new(true, detail is null ? null : ReplyReason.Waiting, detail)
        {
            QueuedSince = stopped is null && detail is not null ? job?.FirstSentAt : null,
        };
    }
}
