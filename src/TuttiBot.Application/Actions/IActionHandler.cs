using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

public interface IActionHandler
{
    string Kind { get; }

    void Execute(BotAction action);
}
