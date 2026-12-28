using System.Text.Json;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Writes the request that shows an action as it is now.</summary>
public sealed class ApprovalDrafter(IActionFiles files, IEnumerable<IActionTarget> targets, ApprovalLifetime lifetime, TimeProvider clock)
{
    public ApprovalRequest Draft(BotAction action) => new(
        Guid.NewGuid(), action.BotId, action.Id, action.Reason, Content(action), ApprovalState.Pending,
        clock.GetUtcNow() + TimeSpan.FromHours(lifetime.Hours), action.Tainted);

    public ActionContent Content(BotAction action) => new(
        action.Kind, action.BotId, action.Values, files.Of(action.Id),
        targets.SingleOrDefault(target => target.Kind == action.Kind)?.Current(action) is { } current ? JsonSerializer.Serialize(current) : null);
}
