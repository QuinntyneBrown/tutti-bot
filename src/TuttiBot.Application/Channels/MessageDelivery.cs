namespace TuttiBot.Application.Channels;

/// <summary>How far a message has come outside this app.</summary>
public sealed record MessageDelivery(NoticeChannel Channel, DeliveryState State);
