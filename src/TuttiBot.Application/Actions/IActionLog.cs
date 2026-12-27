using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

public interface IActionLog
{
    void Reject(BotAction action, string why);
}
