using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Changes;

/// <summary>A job at Tutti that has been silent or has waited for too long, and was not reported yet.</summary>
/// <param name="ByAction">An action started it. Otherwise it is one of the bot's own model jobs.</param>
/// <param name="Reason">Why Tutti says that it waits.</param>
public sealed record StalledJob(Guid RequestId, string Title, bool ByAction, JobStatus Status, string? Reason);
