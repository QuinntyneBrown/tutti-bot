using System.Text.Json;

namespace TuttiBot.Application.Actions;

/// <summary>What the host calls an action where the owner reads it: the kind in plain words, then what it is about.</summary>
public static class ActionTitle
{
    private const int AboutLength = 120;

    private static readonly Dictionary<string, (string Title, string? About)> Kinds = new()
    {
        ["message.owner"] = ("Send you a message", null),
        ["research.run"] = ("Research", "question"),
        ["photos.edit"] = ("Edit photos", null),
        ["watchlist.add"] = ("Watch something new", null),
        ["watchlist.update"] = ("Change a watched item", null),
        ["records.query"] = ("Look something up", null),
        ["records.write"] = ("Write a record", null),
        ["records.delete"] = ("Delete a record", null),
        ["goal.progress"] = ("Note progress on a goal", null),
        ["goal.change"] = ("Change a goal", null),
        ["job.run"] = ("Run a general job", null),
        ["email.send"] = ("Send an email", "subject"),
        ["account.signup"] = ("Sign up for an account", null),
        ["money.spend"] = ("Spend money", null),
    };

    /// <summary>An unlisted kind goes by its own name.</summary>
    public static string Of(string kind, string values)
    {
        if (!Kinds.TryGetValue(kind, out var words))
        {
            return kind;
        }

        using var held = JsonDocument.Parse(values);
        return words.About is { } field && held.RootElement.TryGetProperty(field, out var about) && about.ValueKind == JsonValueKind.String
            ? $"{words.Title}: {Short(about.GetString()!)}"
            : words.Title;
    }

    // One line; a character of two parts is never cut in half.
    private static string Short(string text)
    {
        var line = string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (line.Length <= AboutLength)
        {
            return line;
        }

        var end = char.IsHighSurrogate(line[AboutLength - 2]) ? AboutLength - 2 : AboutLength - 1;
        return line[..end] + "…";
    }
}
