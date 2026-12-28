using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>
/// Entries are added and never changed or deleted. An action that ends writes its own entry in the transaction that
/// ends it, so only a rejection is written here.
/// </summary>
public interface IActionLog
{
    void Reject(BotAction action, string why);
}
