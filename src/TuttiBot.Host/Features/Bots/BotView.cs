using TuttiBot.Domain.Bots;

namespace TuttiBot.Host.Features.Bots;

public sealed record BotView(Guid Id, string Name, string Purpose, string AgentsFile, BotStatus Status)
{
    public static BotView Of(Bot bot) => new(bot.Id, bot.Name, bot.Purpose, bot.AgentsFile, bot.Status);
}
