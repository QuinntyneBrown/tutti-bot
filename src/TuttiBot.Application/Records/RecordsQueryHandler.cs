using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Records;

/// <summary>Lets the query run. <see cref="QueryResultsSection"/> reads the records when the next prompt is built.</summary>
public sealed class RecordsQueryHandler(IActionStore actions) : IActionHandler
{
    public string Kind => RecordsQueryKind.Name;

    public bool SafeToRepeat => true;

    public void Execute(BotAction action) => actions.TryTransition(action.Id, ActionState.Running, ActionState.Done);
}
