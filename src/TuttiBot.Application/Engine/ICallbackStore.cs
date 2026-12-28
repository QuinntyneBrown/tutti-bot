namespace TuttiBot.Application.Engine;

public interface ICallbackStore
{
    bool Handled(Guid deliveryId);

    /// <summary>Remembers the delivery, and forgets those that Tutti can no longer repeat.</summary>
    void Add(Guid deliveryId, DateTimeOffset at);
}
