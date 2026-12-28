using System.Globalization;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Research;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Changes;

/// <summary>
/// Reports each ended job that an action started, once (L2-005). A thinking job raises nothing, or a bot would wake
/// itself without end. The marker is the number of the last job reported.
/// </summary>
public sealed class JobEndedCheck(IEndedJobStore jobs, IResearchStore research) : ICheck
{
    public const string CheckName = "job-ended";

    private const int Limit = 10;
    private const int OutsideLength = 4000;

    public string Name => CheckName;

    public Task<CheckResult?> RunAsync(Bot bot, string? marker, CancellationToken cancellation)
    {
        var last = marker is null ? 0 : long.Parse(marker, CultureInfo.InvariantCulture);
        var ended = jobs.After(bot.Id, last, Limit);
        return Task.FromResult(ended.Count == 0
            ? null
            : new CheckResult([.. ended.Select(Describe)], ended[^1].Number.ToString(CultureInfo.InvariantCulture)));
    }

    private static string Short(string text) => text.Length <= OutsideLength ? text : text[..(OutsideLength - 1)] + "…";

    private DetectedChange Describe(HandledJob ended)
    {
        var title = ActionTitle.Of(ended.Action.Kind, ended.Action.Values);
        var status = ended.Job.State switch
        {
            RequestState.Succeeded => JobStatus.Succeeded,
            RequestState.Cancelled => JobStatus.Cancelled,
            _ => JobStatus.Failed,
        };
        var change = new DetectedChange($"A job you started ended. Its status is {status}. Tell the owner what came of it.")
        {
            Job = new(title, status, ended.Action.WakeUpId),
        };
        // The title quotes what the bot asked for, which can itself hold outside text.
        var found = status == JobStatus.Succeeded && research.Find(ended.Job.Id) is { } result
            ? $"{result.Summary}\n{result.Findings}"
            : ended.Job.Problem;
        return change with
        {
            Outside = Short(found is null ? $"Job: {title}" : $"Job: {title}\n{found}"),
            Source = status == JobStatus.Succeeded ? "job result" : "what Tutti says of the job",
        };
    }
}
