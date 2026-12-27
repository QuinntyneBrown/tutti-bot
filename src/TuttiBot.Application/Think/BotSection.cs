using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Think;

public sealed class BotSection : IPromptSection
{
    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp) =>
        [new($"Bot: {bot.Name}", $"Purpose: {bot.Purpose}\n{bot.AgentsFile}")];
}
