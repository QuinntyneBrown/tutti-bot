namespace TuttiBot.Application.Channels;

/// <summary>A delivery is saved in the transaction that saves its message or request.</summary>
public interface IDeliveryStore
{
    /// <summary>What is still to be sent, oldest first. The delivery of a request goes when it is answered first.</summary>
    IReadOnlyList<Delivery> Pending();

    /// <summary>Moves it from Pending to Sending. False if another took it.</summary>
    bool Claim(Delivery delivery);

    void End(Guid id, DeliveryState state);

    /// <summary>After a stop: what was being sent may have gone out.</summary>
    void EndSendingAsUnclear();
}
