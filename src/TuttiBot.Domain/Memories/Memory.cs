namespace TuttiBot.Domain.Memories;

/// <summary>Something a bot learned from its conversation, with the messages it came from.</summary>
public sealed record Memory(
    Guid Id, Guid BotId, MemoryType Type, string Text, IReadOnlyList<Guid> Sources, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt)
{
    public const int TextLength = 500;

    /// <summary>What <see cref="Model"/> made of the text. Null while no model has read it.</summary>
    public float[]? Vector { get; init; }

    public string? Model { get; init; }
}
