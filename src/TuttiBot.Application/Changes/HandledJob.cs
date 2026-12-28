using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Changes;

/// <summary>A job whose end was handled, numbered in that order, with the action that started it.</summary>
public sealed record HandledJob(long Number, EngineRequest Job, BotAction Action);
