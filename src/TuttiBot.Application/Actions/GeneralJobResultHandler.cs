using TuttiBot.Application.Changes;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Actions;

/// <summary>Posts the outcome of a general job back to the bot's chat once (L2-052 AC6).</summary>
public sealed class GeneralJobResultHandler(IActionStore actions, HostVoice voice, ChangeFeed changes) : IJobResultHandler
{
    public RequestPurpose Purpose => RequestPurpose.General;

    public string? OutputSchema => null;

    public void Handle(EngineRequest request)
    {
        if (request.ActionId is not { } actionId)
        {
            return;
        }

        if (request.State == RequestState.Succeeded)
        {
            if (actions.TryTransition(actionId, ActionState.Running, ActionState.Done))
            {
                var summary = string.IsNullOrWhiteSpace(request.Result) ? "General job finished." : $"General job finished: {request.Result}";
                voice.Say(request.BotId, summary);
            }
        }
        else if (actions.TryTransition(actionId, ActionState.Running, ActionState.Failed))
        {
            voice.Say(request.BotId, "The general job did not finish.");
        }

        changes.Publish("work", request.BotId);
        changes.Publish("bots", request.BotId);
    }
}
