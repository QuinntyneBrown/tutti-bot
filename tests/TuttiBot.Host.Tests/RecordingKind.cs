using System.Collections.Concurrent;
using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Host.Tests;

/// <summary>A kind that takes any values and only notes that it ran.</summary>
internal sealed class RecordingKind(string kind, ConcurrentQueue<BotAction> ran) : IActionKind, IActionHandler
{
    public string Kind => kind;

    public string Use => "{} is a synthetic kind.";

    public string? Refuse(JsonElement values) => null;

    public void Execute(BotAction action) => ran.Enqueue(action);
}
