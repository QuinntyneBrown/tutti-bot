using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Think;

public interface IPromptSection
{
    IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp);
}
