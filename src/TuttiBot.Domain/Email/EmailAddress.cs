using System.Text.RegularExpressions;

namespace TuttiBot.Domain.Email;

/// <summary>One plain address, such as <c>name@example.com</c>: no name, no list and no line break.</summary>
public static partial class EmailAddress
{
    public const int MostLetters = 254;

    public static bool IsOne(string? text) => text is { Length: <= MostLetters } && Form().IsMatch(text);

    [GeneratedRegex(@"\A[^\s\p{C}@<>()\[\]\\,;:""]+@[^\s\p{C}@<>()\[\]\\,;:"".]+(\.[^\s\p{C}@<>()\[\]\\,;:"".]+)+\z")]
    private static partial Regex Form();
}
