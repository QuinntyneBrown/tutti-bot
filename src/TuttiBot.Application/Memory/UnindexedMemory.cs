namespace TuttiBot.Application.Memory;

/// <summary>A memory saved without an embedding vector while the local model was unavailable (L2-064).</summary>
public sealed record UnindexedMemory(Guid Id, Guid BotId, string Text);
