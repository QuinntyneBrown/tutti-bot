using TuttiBot.Domain.Engine;

namespace TuttiBot.Domain.Wake;

/// <param name="WakeUpId">The wake-up that started it.</param>
public sealed record EndedJob(string Title, JobStatus Status, Guid? WakeUpId = null);
