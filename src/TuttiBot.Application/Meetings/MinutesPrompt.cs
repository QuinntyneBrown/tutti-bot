using TuttiBot.Application.Think;
using TuttiBot.Domain.Meetings;

namespace TuttiBot.Application.Meetings;

public static class MinutesPrompt
{
    public const int Budget = ContextBuilder.Budget - 2000;

    public static string WritePart(Meeting meeting, IReadOnlyList<string> names, int partNumber, int totalParts, string chunk) =>
        $"Write concise meeting minutes for \"{meeting.Title}\" (date {meeting.StartedAt:yyyy-MM-dd}, "
        + $"participants: {string.Join(", ", names)}). "
        + $"Part {partNumber} of {totalParts}. Answer only with JSON {{\"summary\":\"...\"}}.\n\n{chunk}";

    public static string Join(Meeting meeting, IReadOnlyList<string> names, IReadOnlyList<string> partSummaries) =>
        $"Combine these ordered meeting minutes parts for \"{meeting.Title}\" (date {meeting.StartedAt:yyyy-MM-dd}, "
        + $"participants: {string.Join(", ", names)}) into one concise minutes record. "
        + $"Answer only with JSON {{\"summary\":\"...\"}}.\n\n"
        + string.Join("\n\n", partSummaries.Select((summary, i) => $"Part {i + 1}: {summary}"));
}
