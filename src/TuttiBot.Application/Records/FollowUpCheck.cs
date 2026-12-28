using System.Text.Json;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Goals;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Goals;
using TuttiBot.Domain.Records;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Records;

/// <summary>
/// Reports each follow-up of the bot's goals and of the records it follows up once, when it falls due (L2-005). The
/// marker holds the day last reported for each that is due, so a new day is reported again.
/// </summary>
public sealed class FollowUpCheck(IRecordStore records, IGoalStore goals, RecordText text, TimeProvider clock) : ICheck
{
    public string Name => "follow-up";

    public Task<CheckResult?> RunAsync(Bot bot, string? marker, CancellationToken cancellation)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var reported = marker is null ? [] : JsonSerializer.Deserialize<Dictionary<Guid, DateOnly>>(marker)!;
        var due = Goals(bot, today).Concat(Records(bot, today)).ToList();
        var changes = due.Where(followUp => !reported.TryGetValue(followUp.Id, out var last) || last != followUp.On)
            .Select(Describe).ToList();
        return Task.FromResult(changes.Count == 0
            ? null
            : new CheckResult(changes, JsonSerializer.Serialize(due.ToDictionary(followUp => followUp.Id, followUp => followUp.On))));
    }

    private static DetectedChange Describe(DueFollowUp due)
    {
        var said = $"A follow-up is due since {due.On:yyyy-MM-dd}. Tell the owner what it is about.";
        return due.Untrusted ? new(said, due.What, "shared record") : new($"{said}\n{due.What}");
    }

    private IEnumerable<DueFollowUp> Goals(Bot bot, DateOnly today) => goals.List(bot.Id)
        .Where(goal => goal.Status == GoalStatus.Active && goal.FollowUpOn <= today)
        .Select(goal => new DueFollowUp(goal.Id, goal.FollowUpOn!.Value, $"- Your goal [{goal.Id}] {goal.Title}", goal.Untrusted));

    private IEnumerable<DueFollowUp> Records(Bot bot, DateOnly today)
    {
        var followed = records.FollowedBy(bot.Id, today);
        return followed.Zip(text.Rows(new Found<SharedRecord>(followed, 0)).Rows, (record, row) =>
            new DueFollowUp(record.Id, record.DueBy(today)!.Value, row.Text, row.Untrusted));
    }
}
