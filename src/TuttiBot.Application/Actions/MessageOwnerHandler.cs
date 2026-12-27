using System.Text.Json;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Actions;

/// <summary>Saves the bot's reply to the owner.</summary>
public sealed class MessageOwnerHandler(IActionStore actions, ChangeFeed changes, ICrashPoint crash, TimeProvider clock) : IActionHandler
{
    public string Kind => "message.owner";

    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        using var values = JsonDocument.Parse(action.Values);
        if (!values.RootElement.TryGetProperty("text", out var text)
            || text.ValueKind != JsonValueKind.String
            || string.IsNullOrWhiteSpace(text.GetString()))
        {
            actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed);
            return;
        }

        var reply = new Message(
            Guid.NewGuid(), action.BotId, Sender.Bot, MessageChannel.Ui, text.GetString()!, clock.GetUtcNow(), action.Tainted);
        actions.CompleteWithMessage(action.Id, reply);
        crash.Reach("after-reply");
        changes.Publish("messages", action.BotId);
    }
}
