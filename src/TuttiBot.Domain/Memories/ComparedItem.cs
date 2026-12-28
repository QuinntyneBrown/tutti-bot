namespace TuttiBot.Domain.Memories;

/// <summary>Something an extraction found that waits to be compared with what the bot remembers.</summary>
/// <param name="Offered">The memories a comparison may replace with it.</param>
public sealed record ComparedItem(int Ordinal, MemoryType Type, string Text, IReadOnlyList<Guid> Sources, IReadOnlyList<Guid> Offered);
