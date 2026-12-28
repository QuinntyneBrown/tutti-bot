using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Watch;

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
            var findings = output.RootElement.GetProperty("findings");
            var now = clock.GetUtcNow();
            research.Save(
                new ResearchResult(
                    request.Id, request.BotId, draft.RootElement.GetProperty("prompt").GetString()!,
                    output.RootElement.GetProperty("summary").GetString()!,
                    findings.GetRawText(), now)
                {
                    Prices = [.. findings.EnumerateArray().Select(finding => Reading(finding, Asked(request), now)).OfType<PriceReading>()],
                },
                request.ActionId);
        }
        else if (request.ActionId is { } action)
        {
            actions.TryTransition(action, ActionState.Running, ActionState.Failed);
        }

        changes.Publish("work", request.BotId);
        changes.Publish("bots", request.BotId);
    }

    /// <summary>The watched items the research was about. A page cannot give a price to another one.</summary>
    private Guid[] Asked(EngineRequest request)
    {
        if (request.ActionId is not { } id || actions.Find(id) is not { } action)
        {
            return [];
        }

        using var values = JsonDocument.Parse(action.Values);
        return ResearchRunKind.WatchItemIds(values.RootElement);
    }

    private static PriceReading? Reading(JsonElement finding, Guid[] asked, DateTimeOffset now) =>
        finding.TryGetProperty("price", out var given)
        && given.TryGetProperty("watchItemId", out var item) && item.TryGetGuid(out var id) && asked.Contains(id)
        && given.GetProperty("amount").TryGetDecimal(out var amount)
        && new Price(amount, given.GetProperty("currency").GetString()!) is { Valid: true } price
            ? new(Guid.NewGuid(), id, price, now, finding.GetProperty("url").GetString()!)
            : null;
}
