namespace TuttiBot.Domain.Actions;

/// <summary>The default policy of ADR 0010. A kind that is not listed as run asks (L2-034).</summary>
public static class DefaultPolicy
{
    private static readonly HashSet<string> Run = new(StringComparer.Ordinal)
    {
        "message.owner", "research.run", "photos.edit", "watchlist.add", "watchlist.update",
        "records.query", "records.write", "goal.progress",
    };

    public static PolicyDecision For(string kind) => Run.Contains(kind) ? PolicyDecision.Run : PolicyDecision.Ask;
}
