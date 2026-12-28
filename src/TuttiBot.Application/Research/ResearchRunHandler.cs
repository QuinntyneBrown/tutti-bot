using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Settings;
using TuttiBot.Application.Think;
using TuttiBot.Application.Wake;
using TuttiBot.Domain;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Research;

/// <summary>Starts a research job on the restricted research profile. The action runs until that job ends.</summary>
public sealed class ResearchRunHandler(
    IActionStore actions,
    IEngineRequestStore requests,
    IResearchStore research,
    ISettingStore settings,
    IWakeStore wakes,
    CallBudget budget,
    RequestPlanner planner,
    SecretGuard guard,
    HostVoice voice) : IActionHandler
{
    public string Kind => "research.run";

    // The request is found by its action, so a second run sends nothing more.
    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        if (requests.FindForAction(action.Id) is not null)
        {
            return;
        }

        try
        {
            var prompt = Prompt(action);
            guard.Check(prompt);
            budget.Reserve(action.BotId);
            var request = planner.Plan(new JobSpec(action.BotId, RequestPurpose.Research, prompt)
            {
                Schema = ResearchSchema.Json,
                Urgent = wakes.Find(action.WakeUpId)?.Origin == WakeOrigin.Message,
                ActionId = action.Id,
            });
            if (request!.State == RequestState.Refused)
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

    private string Prompt(BotAction action)
    {
        if (settings.Get(SettingKeys.ContainmentCheck) is null)
        {
            throw new DomainException(
                "research", "I didn’t start that research: the check that the research agent is contained is not recorded in Settings.");
        }

        using var values = JsonDocument.Parse(action.Values);
        Guid[] ids = values.RootElement.TryGetProperty("watchItemIds", out var given)
            ? [.. given.EnumerateArray().Select(id => id.GetGuid()).Distinct()]
            : [];
        var items = research.Watched(action.BotId, ids);
        return items.Count == ids.Length
            ? ResearchPrompt.Write(values.RootElement.GetProperty("question").GetString()!, items)
            : throw new DomainException("watchItemIds", "I didn’t start that research: a watched item it names does not exist.");
    }
}
