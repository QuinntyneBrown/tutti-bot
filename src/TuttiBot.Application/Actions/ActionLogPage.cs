namespace TuttiBot.Application.Actions;

/// <param name="Page">From 1; the last one when a later page was asked for.</param>
/// <param name="Total">How many entries match.</param>
public sealed record ActionLogPage(IReadOnlyList<ActionLogEntry> Items, int Page, int Total)
{
    public const int Size = 50;
}
