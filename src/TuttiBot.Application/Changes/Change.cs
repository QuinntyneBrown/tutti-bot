namespace TuttiBot.Application.Changes;

/// <summary>Tells the UI which part of its state to read again. It carries no content.</summary>
public sealed record Change(string Area, Guid? BotId);
