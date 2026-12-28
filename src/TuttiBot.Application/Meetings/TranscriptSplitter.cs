using System.Text;

namespace TuttiBot.Application.Meetings;

/// <summary>Splits a meeting transcript into ordered parts that each fit within the prompt budget, leaving nothing out.</summary>
public static class TranscriptSplitter
{
    public static IReadOnlyList<string> Split(IReadOnlyList<string> lines, int budget)
    {
        if (budget <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(budget));
        }

        if (lines.Count == 0)
        {
            return [];
        }

        var parts = new List<string>();
        var current = new StringBuilder();

        foreach (var line in lines)
        {
            if (line.Length > budget)
            {
                if (current.Length > 0)
                {
                    parts.Add(current.ToString());
                    current.Clear();
                }

                for (var offset = 0; offset < line.Length; offset += budget)
                {
                    parts.Add(line.Substring(offset, Math.Min(budget, line.Length - offset)));
                }

                continue;
            }

            var needed = current.Length == 0 ? line.Length : line.Length + 1;
            if (current.Length > 0 && current.Length + needed > budget)
            {
                parts.Add(current.ToString());
                current.Clear();
            }

            if (current.Length > 0)
            {
                current.Append('\n');
            }

            current.Append(line);
        }

        if (current.Length > 0)
        {
            parts.Add(current.ToString());
        }

        return parts;
    }
}
