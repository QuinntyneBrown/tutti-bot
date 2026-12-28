namespace TuttiBot.Application.Actions;

/// <summary>The kinds in the order and words the policy screen shows them.</summary>
public static class PolicyWords
{
    private static readonly List<(string Kind, string Title, bool Outside)> Known =
    [
        ("message.owner", "Send you a message", false),
        ("research.run", "Research on the web", false),
        ("photos.edit", "Edit copies of photos", false),
        ("watchlist.add", "Add to the watchlist", false),
        ("watchlist.update", "Update the watchlist", false),
        ("records.query", "Read shared records", false),
        ("records.write", "Write shared records", false),
        ("records.delete", "Delete shared records", false),
        ("goal.progress", "Add a progress note to a goal", false),
        ("goal.change", "Change a goal", false),
        ("job.run", "Run a general Tutti job", false),
        ("email.send", "Send email", true),
        ("account.signup", "Sign up for an account", true),
        ("money.spend", "Spend money", true),
    ];

    /// <summary>Where the kind stands. One without words comes last, under its own name.</summary>
    public static (int Place, string Title, bool Outside) Of(string kind)
    {
        var place = Known.FindIndex(known => known.Kind == kind);
        return place < 0 ? (Known.Count, kind, false) : (place, Known[place].Title, Known[place].Outside);
    }
}
