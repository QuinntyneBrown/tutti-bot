using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Testing;

/// <summary>
/// A kind whose handler reaches nothing and only records what it is given. The kind of a gate test has no
/// policy entry, so it asks; journeys use it for a kind whose real handler does not exist yet.
/// </summary>
public sealed class RecordingAction(IActionStore actions, List<BotAction> executed, string kind, params FieldRule[] rules)
    : IActionKind, IActionHandler
{
    public const string Unlisted = "test.send";

    public static readonly FieldRule[] Offer =
        [FieldRule.Text("to", 200), FieldRule.Text("price", 20), FieldRule.Text("text", 2000)];

    public string Kind => kind;

    public string Use => "Does nothing.";

    public bool SafeToRepeat => true;

    public string? Refuse(JsonElement values) => rules.Length == 0 ? null : FieldRule.Refuse(values, rules);

    public void Execute(BotAction action)
    {
        lock (executed)
        {
            executed.Add(action);
        }

        actions.TryTransition(action.Id, ActionState.Running, ActionState.Done);
    }
}
