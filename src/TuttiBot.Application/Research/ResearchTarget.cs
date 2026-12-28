using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Research;

/// <summary>The fields of the watched items that go out with the question, so that a request shows all of it.</summary>
public sealed class ResearchTarget(IResearchStore research) : IActionTarget
{
    public string Kind => ResearchRunKind.Name;

    public object? Current(BotAction action)
    {
        using var values = JsonDocument.Parse(action.Values);
        var items = research.Watched(action.BotId, ResearchRunKind.WatchItemIds(values.RootElement));
        return items.Count == 0
            ? null
            : new { watchedItems = items.Select(item => string.Join(" · ", new[] { item.Description, item.Url, item.TargetPrice }.OfType<string>())) };
    }
}
