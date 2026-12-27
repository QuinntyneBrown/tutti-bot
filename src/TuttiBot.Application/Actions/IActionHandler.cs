using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

public interface IActionHandler
{
    string Kind { get; }

    /// <summary>May an action left Running be executed again?</summary>
    bool SafeToRepeat => false;

    void Execute(BotAction action);
}
