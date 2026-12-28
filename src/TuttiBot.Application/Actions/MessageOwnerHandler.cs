using System.Text.Json;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Recovery;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Actions;

/// <summary>Saves the bot's reply to the owner.</summary>
public sealed class MessageOwnerHandler(
    IActionStore actions, IWakeStore wakes, IEngineRequestStore requests, ConversationChannel conversation, ChangeFeed changes, ICrashPoint crash, TimeProvider clock)
    : IActionHandler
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

        var wake = wakes.Find(action.WakeUpId);
        var reply = new Message(
            Guid.NewGuid(), action.BotId, Sender.Bot, conversation.Of(wake), text.GetString()!, clock.GetUtcNow(), action.Tainted)
        {
            Notice = wake?.Origin == WakeOrigin.Message ? null : NoticeKind.Plain,
        };
        actions.CompleteWithMessage(action.Id, reply, Timing(action, wake, reply));
        crash.Reach(CrashPoints.AfterReply);
        changes.Publish("messages", action.BotId);
    }

    /// <summary>Only an answer to the owner has a delay to measure, and not one that waited for an approval.</summary>
    private ReplyTiming? Timing(BotAction action, WakeUp? wake, Message reply) =>
        !action.Approved && wake is { Origin: WakeOrigin.Message }
            ? ReplyTiming.Of(reply.Id, reply.BotId, reply.At - wake.CreatedAt, requests.Thinking(wake.Id))
            : null;
}
