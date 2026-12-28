using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Reads what an action of one kind would change, so the owner sees it and a change of it voids the request.</summary>
public interface IActionTarget
{
    string Kind { get; }

    /// <summary>The target as it is now, or null when it is gone. The host serialises it as JSON.</summary>
    object? Current(BotAction action);
}
