namespace TuttiBot.Domain.Actions;

public enum ActionState
{
    Proposed,
    Waiting,
    Running,
    Done,
    Failed,
    Declined,
    Expired,
}
