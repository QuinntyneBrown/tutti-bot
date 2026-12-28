using TuttiBot.Domain.Goals;

namespace TuttiBot.Host.Features.Goals;

/// <param name="LastNote">The bot's newest progress note, if it has made one.</param>
public sealed record GoalView(
    Guid Id, string Title, string Description, GoalStatus Status, DateOnly? FollowUpOn, GoalNoteView? LastNote)
{
    /// <summary>Written after outside text was read, until the owner confirms it.</summary>
    public bool Unconfirmed { get; init; }

    /// <summary>The same of one of its notes.</summary>
    public bool UnconfirmedNotes { get; init; }

    /// <summary>The request to approve a change the bot wants to make to it.</summary>
    public Guid? ChangeWaiting { get; init; }

    public static GoalView Of(Goal goal, IReadOnlyList<GoalNote> notes) => new(
        goal.Id, goal.Title, goal.Description, goal.Status, goal.FollowUpOn,
        notes.LastOrDefault(note => note.GoalId == goal.Id) is { } last ? new(last.At, last.Text) : null)
    {
        Unconfirmed = goal.Untrusted,
        UnconfirmedNotes = notes.Any(note => note.GoalId == goal.Id && note.Untrusted),
    };
}
