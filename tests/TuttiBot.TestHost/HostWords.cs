using TuttiBot.Domain.Chat;

namespace TuttiBot.TestHost;

public sealed record HostWords(string Bot, NoticeKind Kind, string Text);
