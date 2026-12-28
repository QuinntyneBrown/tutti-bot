namespace TuttiBot.Application.Actions;

/// <summary>An outside action that did not end well.</summary>
/// <param name="reason">What the owner reads.</param>
/// <param name="unclear">It may have happened all the same.</param>
public sealed class OutsideException(string reason, bool unclear, Exception? cause = null) : Exception(reason, cause)
{
    public bool Unclear => unclear;
}
