using System.Text.RegularExpressions;

namespace TuttiBot.Application.Records;

/// <summary>Finds which names a text speaks of: by the whole name, or by one word of it that is long enough.</summary>
public static partial class NamedContacts
{
    public const int Most = 10;

    private const int WordLength = 3;

    /// <summary>The whole names first, and at most ten.</summary>
    public static IReadOnlyList<Guid> In(string text, IReadOnlyDictionary<Guid, string> names)
    {
        var said = Words().Matches(text).Select(word => word.Value).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return
        [
            .. names.Select(name => (name.Key, Words: Words().Matches(name.Value).Select(word => word.Value).ToList()))
                .Select(name => (name.Key, Said: name.Words.Count(said.Contains), All: name.Words.Count, name.Words))
                .Where(name => name.Said > 0 && (name.Said == name.All || name.Words.Any(word => word.Length >= WordLength && said.Contains(word))))
                .OrderBy(name => name.All - name.Said).ThenByDescending(name => name.Said).Select(name => name.Key).Take(Most),
        ];
    }

    // Without what follows an apostrophe, so that "Nana's" names Nana.
    [GeneratedRegex(@"(?<!['’])\b[\p{L}\p{N}]+")]
    private static partial Regex Words();
}
