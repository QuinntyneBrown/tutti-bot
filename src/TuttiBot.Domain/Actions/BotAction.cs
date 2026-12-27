namespace TuttiBot.Domain.Actions;

public sealed record BotAction(
    Guid Id,
    Guid BotId,
    Guid WakeUpId,
    int Step,
    int Ordinal,
    string Kind,
    string Values,
    string Reason,
    ActionState State,
    bool Tainted = false);
