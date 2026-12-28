using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Recovery;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Actions;

/// <summary>Carries out what leaves the computer, one after the other and each at most once (L2-038).</summary>
public sealed partial class OutsideActions(
    IOutsideAttemptStore attempts, ChangeFeed changes, ICrashPoint crash, TimeProvider clock, ILogger<OutsideActions> logger)
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(60);
    private readonly Channel<(BotAction Action, string What, Func<CancellationToken, Task> Effect)> waiting =
        Channel.CreateUnbounded<(BotAction, string, Func<CancellationToken, Task>)>();

    /// <param name="what">What is sent, where the owner reads of it, such as "The email".</param>
    public void Do(BotAction action, string what, Func<CancellationToken, Task> effect) => waiting.Writer.TryWrite((action, what, effect));

    public async Task RunAsync(CancellationToken stopping)
    {
        await foreach (var (action, what, effect) in waiting.Reader.ReadAllAsync(stopping))
        {
            try
            {
                crash.Reach(CrashPoints.BeforeOutsideAction);
                if (attempts.TryBegin(action))
                {
                    await AttemptAsync(action, what, effect, stopping);
                }
            }
            catch (Exception failure)
            {
                // What is saved says how far it came, and the next start goes by that.
                LogFailed(logger, failure, action.Id);
            }
        }
    }

    /// <summary>Nobody knows whether it happened.</summary>
    public void EndUnclear(BotAction action, string what) => End(
        action, OutsideOutcome.Unclear, $"{what} may or may not have been sent, so its outcome is unclear. It won’t be sent again by itself.");

    private async Task AttemptAsync(BotAction action, string what, Func<CancellationToken, Task> effect, CancellationToken stopping)
    {
        crash.Reach(CrashPoints.DuringOutsideAction);
        using var limit = new CancellationTokenSource(Limit, clock);
        using var either = CancellationTokenSource.CreateLinkedTokenSource(limit.Token, stopping);
        try
        {
            await effect(either.Token);
        }
        catch (OutsideException failure) when (!failure.Unclear)
        {
            if (stopping.IsCancellationRequested)
            {
                // The stop came before anything was handed over, so the next start sends it.
                attempts.Forget(action.Id);
                return;
            }

            End(action, OutsideOutcome.NotDone, $"{what} was not sent. {failure.Message}");
            return;
        }
        catch (Exception)
        {
            EndUnclear(action, what);
            return;
        }

        crash.Reach(CrashPoints.AfterOutsideAction);
        End(action, OutsideOutcome.Done, null);
        crash.Reach(CrashPoints.AfterOutsideEnd);
    }

    private void End(BotAction action, OutsideOutcome outcome, string? say)
    {
        var message = say is null ? null : new Message(Guid.NewGuid(), action.BotId, Sender.Host, MessageChannel.Ui, say, clock.GetUtcNow())
        {
            Notice = outcome == OutsideOutcome.Unclear ? NoticeKind.UnclearOutcome : NoticeKind.Plain,
        };
        if (attempts.End(action.Id, outcome, message))
        {
            changes.Publish("work", action.BotId);
            changes.Publish("messages", action.BotId);
            changes.Publish("approvals", action.BotId);
        }
    }

    [LoggerMessage(1, LogLevel.Error, "Outside action {ActionId} stopped part-way")]
    private static partial void LogFailed(ILogger logger, Exception failure, Guid actionId);
}
