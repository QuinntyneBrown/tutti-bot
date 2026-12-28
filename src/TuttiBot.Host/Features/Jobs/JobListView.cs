namespace TuttiBot.Host.Features.Jobs;

/// <param name="More">Older jobs that ended are not listed.</param>
/// <param name="WaitForList">Jobs that may be sent already and wait until Tutti's job list can be read.</param>
/// <param name="TooLarge">The title of a job that was too large to send in the last day.</param>
public sealed record JobListView(IReadOnlyList<JobRow> Jobs, bool More, int WaitForList, string? TooLarge);
