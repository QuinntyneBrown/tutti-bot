namespace TuttiBot.Domain.Memories;

/// <summary>A conversation with messages not yet read for memories. <see cref="Last"/> is its newest batch.</summary>
public sealed record QuietConversation(Guid Id, Guid BotId, ExtractionBatch? Last);
