using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Research;

/// <summary>Saves what a research job found as text from the web, never as anyone's words.</summary>
public sealed class ResearchResultHandler(IResearchStore research, IActionStore actions, ChangeFeed changes, TimeProvider clock)
    : IJobResultHandler
{
    public RequestPurpose Purpose => RequestPurpose.Research;

    public string? OutputSchema => ResearchSchema.Json;

    public void Handle(EngineRequest request)
    {
        if (request.State == RequestState.Succeeded)
        {
            using var output = JsonDocument.Parse(request.Result!);
            using var draft = JsonDocument.Parse(request.Body);
            research.Save(
                new ResearchResult(
                    request.Id, request.BotId, draft.RootElement.GetProperty("prompt").GetString()!,
                    output.RootElement.GetProperty("summary").GetString()!,
                    output.RootElement.GetProperty("findings").GetRawText(), clock.GetUtcNow()),
                request.ActionId);
        }
        else if (request.ActionId is { } action)
        {
            actions.TryTransition(action, ActionState.Running, ActionState.Failed);
        }

        changes.Publish("work", request.BotId);
    }
}
