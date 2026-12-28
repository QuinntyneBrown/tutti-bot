using TuttiBot.Domain.Chat;

namespace TuttiBot.Host.Features.Chat;

public sealed record MessageView(Guid Id, Sender Sender, string Text, DateTimeOffset At, bool Untrusted, Progress? Progress)
{
    public static MessageView Of(Message message) =>
        new(message.Id, message.Sender, message.Text, message.At, message.Untrusted, message.Progress);
}
