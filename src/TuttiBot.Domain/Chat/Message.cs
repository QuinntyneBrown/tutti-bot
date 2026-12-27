namespace TuttiBot.Domain.Chat;

public sealed record Message(
    Guid Id,
    Guid BotId,
    Sender Sender,
    MessageChannel Channel,
    string Text,
    DateTimeOffset At,
    bool Untrusted = false,
    bool TooLong = false)
{
    public const int TextLength = 4000;
}
