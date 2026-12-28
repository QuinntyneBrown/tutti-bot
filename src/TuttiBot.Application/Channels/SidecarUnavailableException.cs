namespace TuttiBot.Application.Channels;

/// <param name="unclear">It may have done what it was asked.</param>
public sealed class SidecarUnavailableException(string message, Exception? inner = null, bool unclear = false) : Exception(message, inner)
{
    public bool Unclear => unclear;
}
