using Microsoft.Extensions.Logging;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Recovery;
using TuttiBot.Application.Think;
using TuttiBot.Domain;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Wake;

/// <summary>Handles one wake-up of one bot from its last saved stage, step by step.</summary>
public sealed partial class WakeUpHandler(
    IWakeStore wakes,
    IBotStore bots,
    IEngineRequestStore requests,
    RequestSignals signals,
    Thinker thinker,
    ActionGate gate,
    ActionKindRegistry kinds,
    ChangeFeed changes,
    ICrashPoint crash,
    CallBudget budget,
    AgentStateMonitor agent,
    HostVoice voice,
    ConversationChannel conversation,
    ILogger<WakeUpHandler> logger)
{
    public async Task HandleAsync(Guid wakeUpId, CancellationToken stopping)
    {
        while (true)
        {
            var wakeUp = wakes.Find(wakeUpId);
            if (wakeUp is null || wakeUp.State is WakeState.Done or WakeState.Held || bots.Find(wakeUp.BotId) is not { } bot)
            {
                return;
            }

            if (bot.Status != BotStatus.Active)
            {
                wakes.SetState(wakeUp.Id, WakeState.Held, HeldReason.Paused);
                return;
            }

            if (wakeUp.State == WakeState.Pending)
            {
                wakes.SetState(wakeUp.Id, WakeState.Handling);
            }

            // Actions a stop left undecided are decided before anything new is asked.
            gate.Decide(wakeUp.Id);
            if (!wakeUp.More)
            {
                break;
            }

            if (wakeUp.StepCount >= bot.Limits.StepsPerWakeUp)
            {
                LogStepLimit(logger, wakeUp.Id, bot.Limits.StepsPerWakeUp);
                Say(wakeUp, "I stopped here: the step limit was reached.");
                break;
            }

            if (!await StepAsync(bot, wakeUp, stopping))
            {
                return;
            }
        }

        wakes.SetState(wakeUpId, WakeState.Done);
        changes.Publish("work", wakes.Find(wakeUpId)?.BotId);
    }

    /// <summary>One thinking step. False when the wake-up is now held or already ended.</summary>
    private async Task<bool> StepAsync(Bot bot, WakeUp wakeUp, CancellationToken stopping)
    {
        var step = wakeUp.StepCount + 1;
        var known = requests.FindStep(wakeUp.Id, step);
        if (wakeUp.Origin != WakeOrigin.Message && known is null or { Withdrawn: true } && agent.Pause is not null)
        {
            wakes.SetState(wakeUp.Id, WakeState.Held, HeldReason.AgentPaused);
            return false;
        }

        var request = known switch
        {
            null => Ask(bot, wakeUp, step, attempt: 1),
            { Withdrawn: true } withdrawn => Ask(bot, wakeUp, step, withdrawn.Attempt, withdrawn.Rebuild + 1, withdrawn.RetryOf),
            var asked => asked,
        };
        if (request is null)
        {
            return false;
        }

        crash.Reach(CrashPoints.AfterThinkRequest);
        request = await signals.WhenEndedAsync(request.Id, stopping);
        if (request.Withdrawn)
        {
            return true; // The loop asks again, without what the owner deleted.
        }

        if (request.State == RequestState.Succeeded && thinker.Read(request.Result) is { } answer)
        {
            var actions = answer.Actions.Select((proposal, ordinal) => new BotAction(
                Guid.NewGuid(), bot.Id, wakeUp.Id, step, ordinal, proposal.Kind,
                (kinds.Find(proposal.Kind)?.Settle(proposal.Values) ?? proposal.Values).GetRawText(),
                proposal.Reason, ActionState.Proposed, wakes.Find(wakeUp.Id)!.Tainted)).ToList();
            crash.Reach(CrashPoints.BeforeStepSaved);
            wakes.SaveStep(wakeUp, step, request.Id, answer.More, actions);
            crash.Reach(CrashPoints.AfterStepSaved);
            return true;
        }

        if (request.State == RequestState.Cancelled)
        {
            Say(wakeUp, "The job was cancelled, so I stopped here.");
            wakes.SetState(wakeUp.Id, WakeState.Done);
            return false;
        }

        if (request.Attempt == 1)
        {
            LogRetry(logger, request.Id);
            return Ask(bot, wakeUp, step, attempt: 2, retryOf: request.Id) is not null;
        }

        LogGaveUp(logger, request.Id);
        Say(wakeUp, "I couldn’t get a usable answer for that. The job in Tutti shows why.");
        wakes.SetState(wakeUp.Id, WakeState.Done);
        return false;
    }

    private EngineRequest? Ask(Bot bot, WakeUp wakeUp, int step, int attempt, int rebuild = 0, Guid? retryOf = null)
    {
        EngineRequest request;
        try
        {
            request = thinker.Ask(bot, wakeUp, step, attempt, rebuild, retryOf);
        }
        catch (DomainException e)
        {
            Say(wakeUp, e.Message);
            wakes.SetState(wakeUp.Id, WakeState.Done);
            return null;
        }

        var today = budget.Today;
        if (!budget.TryReserve(bot.Id))
        {
            wakes.SetState(wakeUp.Id, WakeState.Held, HeldReason.DailyLimit, today);
            if (wakes.TryTellLimit(bot.Id, today))
            {
                voice.Say(bot.Id, "I’ve reached today’s limit, so I’ll answer after midnight.", NoticeKind.DailyLimit, conversation.Of(wakeUp));
            }

            return null;
        }

        requests.Add(request);
        signals.SendNow();
        changes.Publish("work", bot.Id);
        return request;
    }

    private void Say(WakeUp wakeUp, string text) => voice.Say(wakeUp.BotId, text, channel: conversation.Of(wakeUp));

    [LoggerMessage(1, LogLevel.Warning, "Asking again after request {RequestId} gave no usable answer")]
    private static partial void LogRetry(ILogger logger, Guid requestId);

    [LoggerMessage(3, LogLevel.Information, "Wake-up {WakeUpId} stopped: the step limit of {Limit} was reached")]
    private static partial void LogStepLimit(ILogger logger, Guid wakeUpId, int limit);

    [LoggerMessage(2, LogLevel.Warning, "No usable answer after request {RequestId}")]
    private static partial void LogGaveUp(ILogger logger, Guid requestId);
}
