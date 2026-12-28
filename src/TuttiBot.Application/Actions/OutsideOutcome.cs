namespace TuttiBot.Application.Actions;

public enum OutsideOutcome
{
    Done,
    NotDone,

    /// <summary>It may have happened, so it is never repeated by itself (L2-038).</summary>
    Unclear,
}
