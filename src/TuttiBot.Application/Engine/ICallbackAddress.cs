namespace TuttiBot.Application.Engine;

public interface ICallbackAddress
{
    /// <summary>Where Tutti reports the end of a request's job, on this computer. Null until the host listens.</summary>
    string? For(Guid requestId);
}
