using System.Text.Json;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Think;
using TuttiBot.Application.Wake;
using TuttiBot.Domain;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Actions;

/// <summary>Submits the exact owner-approved prompt as a local-only general Tutti job (L2-052 AC6, L2-028 AC3).</summary>
public sealed class GeneralJobHandler(
    IActionStore actions,
    IEngineRequestStore requests,
    IWakeStore wakes,
    CallBudget budget,
    RequestPlanner planner,
    SecretGuard guard,
    HostVoice voice) : IActionHandler
{
    public string Kind => GeneralJobKind.Name;

    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        if (requests.FindForAction(action.Id) is not null)
        {
            return;
        }

        try
        {
            using var values = JsonDocument.Parse(action.Values);
            var prompt = values.RootElement.GetProperty("prompt").GetString()!;
            guard.Check(prompt);
            budget.Reserve(action.BotId);
            var request = planner.Plan(new JobSpec(action.BotId, RequestPurpose.General, prompt)
            {
                LocalOnly = true,
                Urgent = wakes.Find(action.WakeUpId)?.Origin == WakeOrigin.Message,
                ActionId = action.Id,
            });
            if (request?.State == RequestState.Refused)
            {
                actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed);
            }
        }
        catch (DomainException refusal)
        {
            actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed);
            voice.Say(action.BotId, refusal.Message);
        }
    }
}
