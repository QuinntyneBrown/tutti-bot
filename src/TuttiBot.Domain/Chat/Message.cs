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

    /// <summary>No answer: the owner did not ask for it, so it also goes to the channel they chose. Not kept.</summary>
    public bool Notice { get; init; }

    /// <summary>Set on an answer to a progress question; <see cref="Text"/> says the same.</summary>
    public Progress? Progress { get; init; }
}
