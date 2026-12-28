using TuttiBot.Domain.Engine;

namespace TuttiBot.Domain.Wake;

public sealed record EndedJob(string Title, JobStatus Status);
