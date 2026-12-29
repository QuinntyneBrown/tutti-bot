using TuttiBot.Application.Chat;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Records that account sign-up cannot be carried out by Tutti Bot even after owner approval (L2-039 AC3).</summary>
public sealed class AccountSignupHandler(IActionStore actions, HostVoice voice) : IActionHandler
{
    public string Kind => AccountSignupKind.Name;

    public string What => "The sign-up request";

    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        if (actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed))
        {
            voice.Say(action.BotId, "Account sign-up cannot be performed because nothing can carry it out. Nothing was signed up.");
        }
    }
}
