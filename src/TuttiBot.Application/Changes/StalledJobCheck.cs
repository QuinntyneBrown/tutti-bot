using TuttiBot.Application.Engine;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Changes;

/// <summary>
/// Reports each job that is silent or queued for longer than the bot's limits, once (L2-005). A bot hears of the jobs
/// it started. Of its model jobs the host tells the owner itself, or the bot would think about its thinking.
/// </summary>
public sealed class StalledJobCheck(IStalledJobStore jobs, EngineStatus engine, TimeProvider clock) : ICheck
{
    // What was printed while the host was off is not known, so silence counts from its start.
    private readonly DateTimeOffset start = clock.GetUtcNow();

    public string Name => "stalled-job";

    public Task<CheckResult?> RunAsync(Bot bot, string? marker, CancellationToken cancellation)
    {
        var now = clock.GetUtcNow();
        var (running, queued) = (TimeSpan.FromMinutes(bot.Limits.RunningStallMinutes), TimeSpan.FromMinutes(bot.Limits.QueuedStallMinutes));
        if (engine.State != EngineState.Connected)
        {
            return Task.FromResult<CheckResult?>(null); // How its jobs do is not known.
        }

        var stalled = jobs.Stalled(bot.Id, now - start >= running ? now - running : DateTimeOffset.MinValue, now - queued);
        return Task.FromResult(stalled.Count == 0
            ? null
            : new CheckResult([.. stalled.Where(job => job.ByAction).Select(job => Change(job, bot.Limits))], $"{now:O}")
            {
                StalledJobs = [.. stalled.Select(job => job.RequestId)],
                Notices = [.. stalled.Where(job => !job.ByAction).Select(job => Notice(job, bot, now))],
            });
    }

    private static DetectedChange Change(StalledJob job, BotLimits limits) => new(
        $"A job you started looks stalled: {State(job, limits)}. Tell the owner, who can cancel it on the Jobs screen.",
        job.Reason is null ? $"Job: {job.Title}" : $"Job: {job.Title}\n{job.Reason}", "what Tutti says of the job");

    private static Message Notice(StalledJob job, Bot bot, DateTimeOffset now) => new(
        Guid.NewGuid(), bot.Id, Sender.Host, MessageChannel.Ui,
        $"“{job.Title}” looks stalled: {State(job, bot.Limits)}. {(job.Reason is null ? "" : $"Tutti says: “{job.Reason.TrimEnd('.')}.” ")}"
        + "You can cancel it on the Jobs screen.", now) { Notice = NoticeKind.StalledJob };

    private static string State(StalledJob job, BotLimits limits) => job.Status == JobStatus.Running
        ? $"it has printed nothing for {Minutes(limits.RunningStallMinutes)}"
        : $"it has waited in the queue for {Minutes(limits.QueuedStallMinutes)}";

    private static string Minutes(int count) => count == 1 ? "1 minute" : $"{count} minutes";
}
