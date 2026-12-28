using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>
/// What outside text may cause without the owner (L2-052, ADR 0015). It names the kinds that stay inside, so that an
/// outside, unrestricted or later added kind asks whatever the policy says. Research asks too: its question goes out.
/// </summary>
public static class TaintRule
{
    private static readonly HashSet<string> StaysInside = new(StringComparer.Ordinal)
    {
        "message.owner", "watchlist.add", "watchlist.update", "records.query", "records.write", "goal.progress",
    };

    public static bool Asks(BotAction action) => action.Tainted && !StaysInside.Contains(action.Kind);
}
