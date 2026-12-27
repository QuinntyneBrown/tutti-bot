namespace TuttiBot.Host.Features.Chat;

public sealed record TranscriptPage(IReadOnlyList<MessageView> Items, bool More, ReplyState Reply);
