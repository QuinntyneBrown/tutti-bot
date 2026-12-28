using System.Threading.Channels;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Carries out what leaves the computer, one after the other and each at most once.</summary>
public sealed class OutsideActions(IActionStore actions, HostVoice voice, ChangeFeed changes, TimeProvider clock)
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(60);
    private readonly Channel<(BotAction Action, string What, Func<CancellationToken, Task> Effect)> waiting =
        Channel.CreateUnbounded<(BotAction, string, Func<CancellationToken, Task>)>();

    /// <param name="what">What it is called where the owner reads of it, such as "The email".</param>
    public void Do(BotAction action, string what, Func<CancellationToken, Task> effect) => waiting.Writer.TryWrite((action, what, effect));

    public async Task RunAsync(CancellationToken stopping)
    {
        await foreach (var (action, what, effect) in waiting.Reader.ReadAllAsync(stopping))
        {
            using var limit = new CancellationTokenSource(Limit, clock);
            using var either = CancellationTokenSource.CreateLinkedTokenSource(limit.Token, stopping);
            try
            {
                await effect(either.Token);
                End(action, ActionState.Done, null);
            }
            catch (OutsideException failure)
            {
                End(action, ActionState.Failed, failure.Unclear
                    ? $"{what} may or may not have been sent. {failure.Message} It isn’t sent again by itself."
                    : $"{what} was not sent. {failure.Message}");
            }
            catch (Exception) when (!stopping.IsCancellationRequested)
            {
                End(action, ActionState.Failed, $"{what} may or may not have been sent. It isn’t sent again by itself.");
            }
        }
    }

    private void End(BotAction action, ActionState state, string? say)
    {
        if (actions.TryTransition(action.Id, ActionState.Running, state) && say is not null)
        {
            voice.Say(action.BotId, say);
        }

        changes.Publish("work", action.BotId);
    }
}
