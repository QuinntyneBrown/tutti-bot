namespace TuttiBot.Application.Channels;

/// <summary>A delivery is saved in the transaction that saves its message or request.</summary>
public interface IDeliveryStore
{
    /// <summary>What is still to be sent, oldest first. The delivery of a request goes when it is answered first.</summary>
    IReadOnlyList<Delivery> Pending();

    /// <summary>Moves it from Pending to Sending. False if another took it.</summary>
    bool Claim(Delivery delivery);

    /// <summary>Move a claimed notice to email under the same delivery key, never replaying it on reconnection.</summary>
    bool UseEmail(Guid id);

    /// <summary>Requests and system notices that still matter and could not be delivered.</summary>
    int FailedNotices { get; }

    void End(Guid id, DeliveryState state);

    /// <summary>Moves a message that failed or is unclear back to Pending. False if it is neither.</summary>
    bool TryAgain(Guid messageId);

    /// <summary>How far each of these messages has come; none for one that only this app shows.</summary>
    IReadOnlyDictionary<Guid, MessageDelivery> Of(IReadOnlyList<Guid> messageIds);

    /// <summary>After a stop: what was being sent may have gone out.</summary>
    void EndSendingAsUnclear();
}
