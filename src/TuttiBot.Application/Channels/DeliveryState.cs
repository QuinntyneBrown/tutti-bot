namespace TuttiBot.Application.Channels;

public enum DeliveryState
{
    Pending,
    Sending,
    Sent,

    /// <summary>It did not go out.</summary>
    Failed,

    /// <summary>It may have gone out, so it is not sent again by itself.</summary>
    Unclear,
}
