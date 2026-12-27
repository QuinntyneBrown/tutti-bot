namespace TuttiBot.Application.Bots;

/// <summary>The one bot a private query is about. Model output and request bodies never create one (L2-020).</summary>
public sealed class BotScope
{
    internal BotScope(Guid botId) => BotId = botId;

    public Guid BotId { get; }
}
