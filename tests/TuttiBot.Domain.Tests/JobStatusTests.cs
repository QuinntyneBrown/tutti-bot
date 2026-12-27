using TuttiBot.Domain.Engine;

namespace TuttiBot.Domain.Tests;

public sealed class JobStatusTests
{
    // Traces to: L2-030
    [Theory]
    [InlineData(JobStatus.Queued, 1, JobStatus.Running, 1, true)]
    [InlineData(JobStatus.Running, 1, JobStatus.Queued, 1, false)]
    [InlineData(JobStatus.Running, 1, JobStatus.Queued, 2, true)]
    [InlineData(JobStatus.Succeeded, 1, JobStatus.Running, 2, false)]
    [InlineData(JobStatus.Running, 2, JobStatus.Succeeded, 1, false)]
    public void A_status_never_moves_backwards(JobStatus saved, int savedAttempt, JobStatus next, int attempt, bool accepted) =>
        Assert.Equal(accepted, JobProgress.Accepts(saved, savedAttempt, next, attempt));
}
