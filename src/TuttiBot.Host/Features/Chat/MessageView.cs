using TuttiBot.Application.Channels;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Host.Features.Chat;

/// <param name="Delivery">Null when it goes nowhere but here.</param>
public sealed record MessageView(
    Guid Id, Sender Sender, MessageChannel Channel, string Text, DateTimeOffset At, bool Untrusted, Progress? Progress, MessageDelivery? Delivery)
{
    public static MessageView Of(Message message, MessageDelivery? delivery = null) =>
        new(message.Id, message.Sender, message.Channel, message.Text, message.At, message.Untrusted, message.Progress, delivery);
}
