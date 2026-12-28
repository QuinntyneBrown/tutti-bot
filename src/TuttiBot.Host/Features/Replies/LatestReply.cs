using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Features.Replies;

/// <summary>The newest reply of any bot, which the UI announces when it is new. <see cref="Job"/> is what it reports.</summary>
public sealed record LatestReply(Guid Id, Guid BotId, string Bot, string Text, EndedJob? Job);
