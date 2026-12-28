using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Features.Replies;

/// <summary>The newest reply of any bot or notice of the host, which the UI announces when it is new.</summary>
/// <param name="Notice">Set on a notice of the host.</param>
/// <param name="Job">The ended job that a reply reports.</param>
public sealed record LatestReply(Guid Id, Guid BotId, string Bot, string Text, NoticeKind? Notice, EndedJob? Job);
