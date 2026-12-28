namespace TuttiBot.Application.Channels;

/// <summary>One way to reach the owner outside this app.</summary>
public interface IDeliveryChannel
{
    NoticeChannel Channel { get; }

    /// <summary>Tries once. The answer is Sent, Failed or Unclear.</summary>
    Task<DeliveryState> SendAsync(Delivery delivery, CancellationToken cancellation);
}
