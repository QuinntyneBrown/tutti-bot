using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

public interface IActionHandler
{
    string Kind { get; }

    /// <summary>What an outside kind sends, where the owner reads of it.</summary>
    string What => "An action";

    /// <summary>May an action left Running be executed again?</summary>
    bool SafeToRepeat => false;

    void Execute(BotAction action);
}
