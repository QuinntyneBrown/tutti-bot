using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Host.Tests;

/// <summary>A kind without a policy entry, so it asks, and a handler that only records what it is given.</summary>
internal sealed class RecordingAction(IActionStore actions, List<BotAction> executed) : IActionKind, IActionHandler
{
    public const string Name = "test.send";

    public string Kind => Name;

    public string Use => "`to`, `price`, `text`: sends nothing.";

    public bool SafeToRepeat => true;

    public string? Refuse(JsonElement values) =>
        FieldRule.Refuse(values, FieldRule.Text("to", 200), FieldRule.Text("price", 20), FieldRule.Text("text", 2000));

    public void Execute(BotAction action)
    {
        lock (executed)
        {
            executed.Add(action);
        }

        actions.TryTransition(action.Id, ActionState.Running, ActionState.Done);
    }
}
