using System.Globalization;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Goals;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Goals;

/// <summary>Every active goal of the bot, never left out for length, with its last notes, which can be.</summary>
public sealed class GoalsSection(IGoalStore goals) : IPromptSection
{
    private const int NotesPerGoal = 3;
    private const int NoteLength = 200;

    public IEnumerable<PromptPart> Parts(Bot bot, WakeUp wakeUp)
    {
        var active = goals.List(bot.Id).Where(goal => goal.Status == GoalStatus.Active).ToList();
        var notes = goals.Notes(bot.Id, NotesPerGoal).Where(note => active.Any(goal => goal.Id == note.GoalId));
        return active
            .Select(goal => new PromptPart("Your goals", Line(goal), Source: goal.Untrusted ? "goal" : null))
            .Concat(notes.Select(note => new PromptPart("Progress on your goals", Line(note), 2, note.Untrusted ? "goal note" : null)));
    }

    private static string Line(GoalNote note)
    {
        var text = note.Text.Length > NoteLength ? note.Text[..NoteLength] + "…" : note.Text;
        return $"- [{note.GoalId}] {note.At.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}: {text}";
    }

    private static string Line(Goal goal)
    {
        var description = goal.Description.Length > 0 ? $": {goal.Description}" : "";
        var followUp = goal.FollowUpOn is { } on
            ? $" (follow up on {on.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)})"
            : "";
        return $"- [{goal.Id}] {goal.Title}{description}{followUp}";
    }
}
