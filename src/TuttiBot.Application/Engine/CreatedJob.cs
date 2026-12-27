namespace TuttiBot.Application.Engine;

public sealed record CreatedJob(Guid JobId, bool Deduplicated, JobWaiting? Waiting);
