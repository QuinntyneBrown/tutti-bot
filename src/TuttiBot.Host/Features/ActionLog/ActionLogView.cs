namespace TuttiBot.Host.Features.ActionLog;

/// <param name="Page">From 1; the last one when a later page was asked for.</param>
/// <param name="Total">How many entries match.</param>
public sealed record ActionLogView(IReadOnlyList<ActionLogRow> Items, int Page, int Total);
