namespace TuttiBot.Domain.Memories;

/// <summary>A memory as the owner sees it.</summary>
/// <param name="SaidAt">When the last of its messages was sent, if any is left.</param>
/// <param name="Corrected">The owner wrote its text.</param>
public sealed record KeptMemory(
    Guid Id, MemoryType Type, string Text, MemoryOrigin Origin, DateTimeOffset? SaidAt, bool Corrected, DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
