namespace TuttiBot.Application.Chat;

/// <summary>Recognises "How's it going?" in any case, with or without punctuation or the apostrophe (L2-014).</summary>
public static class ProgressQuestion
{
    public static bool Matches(string text) =>
        text.Length <= 100
        && string.Concat(text.Where(char.IsLetter)).Equals("howsitgoing", StringComparison.OrdinalIgnoreCase)
        && !text.Any(char.IsDigit);
}
