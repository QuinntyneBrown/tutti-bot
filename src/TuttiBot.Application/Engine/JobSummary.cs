using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

public sealed record JobSummary(Guid JobId, string Title, JobStatus Status);
